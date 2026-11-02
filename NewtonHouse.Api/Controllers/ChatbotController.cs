#nullable disable
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Dtos.Chatbot;
using NewtonHouse.Core.Dtos.Common;

namespace NewtonHouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class ChatbotController(
    DBContext db,
    IConfiguration config,
    IHttpClientFactory clientFactory,
    ILogger<ChatbotController> logger) : ControllerBase
{
    private readonly DBContext _db = db;
    private readonly IConfiguration _config = config;
    private readonly IHttpClientFactory _clientFactory = clientFactory;
    private readonly ILogger<ChatbotController> _logger = logger;

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ChatbotResponseDto>>> Ask([FromBody] ChatbotRequestDto request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(ApiResponse<ChatbotResponseDto>.Fail("Query cannot be empty."));

        var userMessage = request.Message.Trim();
        var apiKey = _config["Gemini:ApiKey"];
        var model = _config["Gemini:Model"] ?? "gemini-3.5-flash";

        // 1. Build live RAG context for Student or Parent
        var (studentContext, latestMarkSummary) = await BuildUserContextAsync();

        // 2. Offline / placeholder key fallback
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("YOUR_"))
        {
            return Ok(ApiResponse<ChatbotResponseDto>.Ok(GetFallbackRoute(userMessage, latestMarkSummary)));
        }

        // 3. Call Gemini API
        var client = _clientFactory.CreateClient("GeminiClient");
        var geminiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

        var systemPrompt = $@"You are the Newton House Student Intranet Navigator assistant. Your goal is to guide students, parents, and staff and answer quick academic questions using their live profile data.
--- CURRENT USER DATA ---
{studentContext}
-------------------------
Site Routes:
- Dashboard: /Dashboard
- Academic Centre (Marks, Assessments, Reports, Timetable): /Academics/Centre
- Notice Board (Events, Emergency Alerts, Circulars): /Operations/Notices
- Digital Consent Forms (Excursions, Medical, POPIA, Indemnity): /Operations/ConsentForms
- Campus Maps & Transport (Parking, Drop-off zones, Bus routes): /Operations/Maps
- Contacts Directory (Teacher emails, Student Support): /People/Contacts
- Media Gallery (Photos, Videos, Podcasts, Trailers): /Operations/Gallery
- Fees & Statements (Invoices, Payments, Proof of Payment): /Payments

Instructions:
1. If the user asks about marks, scores, or academics, use the user data above to give a specific, personal answer.
2. If directing them to a page, provide the corresponding suggestedRoute and actionLabel from the Site Routes list above.
3. Respond ONLY in valid JSON matching this schema:
{{
  ""reply"": ""<helpful, polite answer under 2 sentences>"",
  ""suggestedRoute"": ""<matching relative URL or null>"",
  ""actionLabel"": ""<button text like 'Go to Academic Centre' or null>""
}}";

        var payload = new
        {
            systemInstruction = new { parts = new[] { new { text = systemPrompt } } },
            contents = new[] { new { parts = new[] { new { text = userMessage } } } },
            generationConfig = new { responseMimeType = "application/json", temperature = 0.2 }
        };

        try
        {
            var response = await client.PostAsJsonAsync(geminiUrl, payload);
            if (!response.IsSuccessStatusCode && !string.Equals(model, "gemini-3.5-flash-lite", StringComparison.OrdinalIgnoreCase))
            {
                // Fallback to flash-lite if the primary model is busy or unavailable
                var fallbackUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={apiKey}";
                var fallbackResponse = await client.PostAsJsonAsync(fallbackUrl, payload);
                if (fallbackResponse.IsSuccessStatusCode)
                {
                    response = fallbackResponse;
                }
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gemini returned {StatusCode}; using smart fallback.", response.StatusCode);
                return Ok(ApiResponse<ChatbotResponseDto>.Ok(GetFallbackRoute(userMessage, latestMarkSummary)));
            }

            using var resDoc = await response.Content.ReadFromJsonAsync<JsonDocument>();

            if (resDoc?.RootElement.TryGetProperty("candidates", out var candidates) == true
                && candidates.GetArrayLength() > 0
                && candidates[0].TryGetProperty("content", out var contentEl)
                && contentEl.TryGetProperty("parts", out var parts)
                && parts.GetArrayLength() > 0
                && parts[0].TryGetProperty("text", out var textEl))
            {
                var content = textEl.GetString()?.Trim();
                if (!string.IsNullOrWhiteSpace(content))
                {
                    if (content.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
                        content = content.Substring(7);
                    else if (content.StartsWith("```"))
                        content = content.Substring(3);

                    if (content.EndsWith("```"))
                        content = content.Substring(0, content.Length - 3);

                    content = content.Trim();

                    var parsed = JsonSerializer.Deserialize<ChatbotResponseDto>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (parsed is not null && !string.IsNullOrWhiteSpace(parsed.Reply))
                        return Ok(ApiResponse<ChatbotResponseDto>.Ok(parsed));
                }
            }

            return Ok(ApiResponse<ChatbotResponseDto>.Ok(GetFallbackRoute(userMessage, latestMarkSummary)));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Chatbot Gemini call failed; returning smart fallback.");
            return Ok(ApiResponse<ChatbotResponseDto>.Ok(GetFallbackRoute(userMessage, latestMarkSummary)));
        }
    }

    private async Task<(string ContextPrompt, string LatestMarkSummary)> BuildUserContextAsync()
    {
        if (User?.Identity?.IsAuthenticated != true)
            return ("User is not currently logged in.", null);

        try
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var username = User.FindFirstValue(ClaimTypes.Name) ?? User.Identity?.Name;
            int.TryParse(userIdStr, out var userId);

            Core.Models.Student student = null;

            if (User.IsInRole(UserRoles.Student))
            {
                student = await _db.Students
                    .AsNoTracking()
                    .Include(s => s.User)
                    .Include(s => s.Grade)
                    .Include(s => s.AssessmentResults)
                        .ThenInclude(r => r.Assessment)
                            .ThenInclude(a => a.Subject)
                    .FirstOrDefaultAsync(s => (userId > 0 && s.UserID == userId) || s.User.Username == username);
            }
            else if (User.IsInRole(UserRoles.Parent) && userId > 0)
            {
                student = await _db.Students
                    .AsNoTracking()
                    .Include(s => s.User)
                    .Include(s => s.Grade)
                    .Include(s => s.AssessmentResults)
                        .ThenInclude(r => r.Assessment)
                            .ThenInclude(a => a.Subject)
                    .FirstOrDefaultAsync(s => s.Parents.Any(p => p.UserID == userId));
            }

            if (student is null)
            {
                return ($"Logged-in User: {username} (Role: {User.FindFirstValue(ClaimTypes.Role) ?? "User"})", null);
            }

            var results = student.AssessmentResults
                .Where(r => r.Mark != null && r.Assessment != null && r.Assessment.Subject != null)
                .OrderByDescending(r => r.RecordedAt)
                .Take(5)
                .ToList();

            var resultsLines = results
                .Select(r => $"{r.Assessment.Subject.Description}: {r.Assessment.AssessmentName} - Mark: {r.Mark}/{r.Assessment.TotalMarks}")
                .ToList();

            var gradeLabel = student.Grade != null ? $"{student.Grade.GradeLevel} {student.Grade.ClassSymbol}" : "N/A";
            var contextPrompt = $"Student Name: {student.User?.FullName} (Grade {gradeLabel})\n" +
                                $"Recent Assessment Marks:\n" +
                                (resultsLines.Count > 0 ? string.Join("\n", resultsLines) : "No graded assessments recorded yet.");

            string latestMarkSummary = null;
            if (results.Count > 0)
            {
                var top = results[0];
                latestMarkSummary = $"Hi {student.User?.Firstname}! Your latest recorded mark is {top.Mark}/{top.Assessment.TotalMarks} in {top.Assessment.Subject.Description} ({top.Assessment.AssessmentName}). You can view all your marks and report cards in the Academic Centre.";
            }

            return (contextPrompt, latestMarkSummary);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to build student context for chatbot.");
            return ("User context unavailable.", null);
        }
    }

    public static ChatbotResponseDto GetFallbackRoute(string userMessage, string latestMarkSummary = null)
    {
        var lower = userMessage.ToLowerInvariant();
        string route = "/Dashboard", label = "Go to Dashboard", reply = "I can help you navigate across the Newton House portal. Ask me about marks, notices, consent forms, maps, contacts, fees, or the media gallery.";

        if (lower.Contains("mark") || lower.Contains("grade") || lower.Contains("academic") || lower.Contains("assessment") || lower.Contains("report") || lower.Contains("timetable") || lower.Contains("subject") || lower.Contains("test") || lower.Contains("exam"))
        {
            route = "/Academics/Centre";
            label = "Go to Academic Centre";
            reply = !string.IsNullOrWhiteSpace(latestMarkSummary)
                ? latestMarkSummary
                : "View subject marks, timetables, report cards, and upcoming assessments in the Academic Centre.";
        }
        else if (lower.Contains("notice") || lower.Contains("event") || lower.Contains("alert") || lower.Contains("meeting") || lower.Contains("circular") || lower.Contains("announcement"))
        {
            route = "/Operations/Notices";
            label = "Go to Notice Board";
            reply = "School circulars, announcements, and event alerts are posted on the Notice Board.";
        }
        else if (lower.Contains("form") || lower.Contains("consent") || lower.Contains("sign") || lower.Contains("medical") || lower.Contains("popia") || lower.Contains("indemnity") || lower.Contains("excursion") || lower.Contains("policy"))
        {
            route = "/Operations/ConsentForms";
            label = "Go to Consent Forms";
            reply = "Consent, indemnity, excursion, medical, and POPIA forms are available to sign digitally online.";
        }
        else if (lower.Contains("map") || lower.Contains("parking") || lower.Contains("campus") || lower.Contains("drop-off") || lower.Contains("bus") || lower.Contains("transport") || lower.Contains("route") || lower.Contains("field"))
        {
            route = "/Operations/Maps";
            label = "Go to Campus Maps";
            reply = "View campus parking lots, drop-off zones, sports fields, and bus transport routes on our Campus Maps page.";
        }
        else if (lower.Contains("contact") || lower.Contains("teacher") || lower.Contains("email") || lower.Contains("staff") || lower.Contains("support") || lower.Contains("phone") || lower.Contains("principal"))
        {
            route = "/People/Contacts";
            label = "Go to Contacts Directory";
            reply = "Find teacher emails, department heads, and student support details in the Contacts Directory.";
        }
        else if (lower.Contains("gallery") || lower.Contains("photo") || lower.Contains("video") || lower.Contains("podcast") || lower.Contains("media") || lower.Contains("trailer") || lower.Contains("sport"))
        {
            route = "/Operations/Gallery";
            label = "Go to Media Gallery";
            reply = "Photos, production trailers, sports highlights, and podcasts are available in the Media Gallery.";
        }
        else if (lower.Contains("fee") || lower.Contains("invoice") || lower.Contains("pay") || lower.Contains("statement") || lower.Contains("finance") || lower.Contains("proof"))
        {
            route = "/Payments";
            label = "Go to Fees & Payments";
            reply = "View fee statements, invoices, and upload proof of payment in the Fees & Payments section.";
        }

        return new ChatbotResponseDto
        {
            Reply = reply,
            SuggestedRoute = route,
            ActionLabel = label
        };
    }
}
