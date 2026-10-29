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
[Authorize]
public class ChatbotController : ControllerBase
{
    private readonly DBContext _db;
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<ChatbotController> _logger;

    public ChatbotController(
        DBContext db,
        IConfiguration config,
        IHttpClientFactory clientFactory,
        ILogger<ChatbotController> logger)
    {
        _db = db;
        _config = config;
        _clientFactory = clientFactory;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ChatbotResponseDto>>> Ask([FromBody] ChatbotRequestDto request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(ApiResponse<ChatbotResponseDto>.Fail("Query cannot be empty."));

        var userMessage = request.Message.Trim();
        var apiKey = _config["Gemini:ApiKey"];

        // Only send student data if the caller is a Student.
        string studentContext = User.IsInRole("Student")
            ? await BuildStudentContextAsync(User.FindFirstValue(ClaimTypes.Name))
            : "User is not a student.";

        // Fallback if the Gemini key is missing or placeholder
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("YOUR_"))
        {
            return Ok(ApiResponse<ChatbotResponseDto>.Ok(GetFallbackRoute(userMessage)));
        }

        var client = _clientFactory.CreateClient("GeminiClient");
        var geminiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={apiKey}";

        var systemPrompt = $@"You are the Newton House Student Intranet Navigator assistant. Your goal is to guide students and answer quick academic questions using their live profile data.
--- CURRENT USER DATA ---
{studentContext}
-------------------------
Site Routes:
- Dashboard: /Dashboard
- Academic Centre (Marks, Assessments, Reports): /Academic
- Notice Board (Events, Emergency Alerts): /Notices
- Digital Forms (Excursions, Medical, Consent): /Forms
- Campus Maps (Parking, Drop-off zones): /Maps
- Contacts (Teacher emails, Support): /Contacts
- Gallery (Photos, Videos, Podcasts): /Gallery

Instructions:
1. If the user asks about their marks, scores, or academics, use the user data above to give a specific, personal answer.
2. If directing them to a page, provide the corresponding suggestedRoute and actionLabel.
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

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gemini returned {StatusCode}", response.StatusCode);
                return Ok(ApiResponse<ChatbotResponseDto>.Ok(GetFallbackRoute(userMessage)));
            }

            using var resDoc = await response.Content.ReadFromJsonAsync<JsonDocument>();

            // Try to extract candidates[0].content.parts[0].text safely.
            if (resDoc?.RootElement.TryGetProperty("candidates", out var candidates) == true
                && candidates.GetArrayLength() > 0
                && candidates[0].TryGetProperty("content", out var contentEl)
                && contentEl.TryGetProperty("parts", out var parts)
                && parts.GetArrayLength() > 0
                && parts[0].TryGetProperty("text", out var textEl))
            {
                var content = textEl.GetString();

                if (!string.IsNullOrWhiteSpace(content))
                {
                    var parsed = JsonSerializer.Deserialize<ChatbotResponseDto>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (parsed is not null)
                        return Ok(ApiResponse<ChatbotResponseDto>.Ok(parsed));
                }
            }

            _logger.LogInformation("Gemini response had no usable content — using fallback.");
            return Ok(ApiResponse<ChatbotResponseDto>.Ok(GetFallbackRoute(userMessage)));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Chatbot request failed — returning fallback.");
            return Ok(ApiResponse<ChatbotResponseDto>.Ok(new ChatbotResponseDto
            {
                Reply = "Assistant is momentarily unavailable. Please check the side navigation menu."
            }));
        }
    }

    private async Task<string> BuildStudentContextAsync(string username)
    {
        if (string.IsNullOrEmpty(username))
            return "User is not currently logged in as a student.";

        try
        {
            var student = await _db.Students
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.AssessmentResults)
                    .ThenInclude(r => r.Assessment)
                        .ThenInclude(a => a.Subject)
                .FirstOrDefaultAsync(s => s.User.Username == username);

            if (student is null)
                return "User is not currently logged in as a student.";

            var resultsSummary = student.AssessmentResults
                .Take(5)
                .Select(r => $"{r.Assessment.Subject.Description}: {r.Assessment.AssessmentName} - Mark: {r.Mark}/{r.Assessment.TotalMarks}")
                .ToList();

            return $"Student Name: {student.User.FullName}\n" +
                   $"Recent Assessment Marks:\n" +
                   (resultsSummary.Any() ? string.Join("\n", resultsSummary) : "No graded assessments recorded yet.");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to build student context for chatbot.");
            return "User is not currently logged in as a student.";
        }
    }

    public static ChatbotResponseDto GetFallbackRoute(string userMessage)
    {
        var lower = userMessage.ToLowerInvariant();
        string route = "/Dashboard", label = "Dashboard", reply = "I can help you navigate across the portal.";

        if (lower.Contains("mark") || lower.Contains("grade") || lower.Contains("academic") || lower.Contains("assessment") || lower.Contains("report"))
        {
            route = "/Academic"; label = "Academic Centre"; reply = "View your subject marks and assessments in the Academic Centre.";
        }
        else if (lower.Contains("notice") || lower.Contains("event") || lower.Contains("alert") || lower.Contains("meeting"))
        {
            route = "/Notices"; label = "Notice Board"; reply = "School circulars and event alerts are posted on the Notice Board.";
        }
        else if (lower.Contains("form") || lower.Contains("consent") || lower.Contains("sign") || lower.Contains("medical") || lower.Contains("popia"))
        {
            route = "/Forms"; label = "Digital Forms"; reply = "Consent, indemnity, excursion, and POPIA forms are available to complete online.";
        }
        else if (lower.Contains("map") || lower.Contains("parking") || lower.Contains("campus") || lower.Contains("drop-off"))
        {
            route = "/Maps"; label = "Campus Maps"; reply = "View parking lots, drop-off areas, and facilities on our campus maps.";
        }
        else if (lower.Contains("contact") || lower.Contains("teacher") || lower.Contains("email") || lower.Contains("staff"))
        {
            route = "/Contacts"; label = "Contacts Directory"; reply = "Reach out to teachers and student support via the Contacts directory.";
        }
        else if (lower.Contains("gallery") || lower.Contains("photo") || lower.Contains("video") || lower.Contains("podcast"))
        {
            route = "/Gallery"; label = "Media Gallery"; reply = "Photos, match highlights, and podcasts are stored in the Media Gallery.";
        }

        return new ChatbotResponseDto
        {
            Reply = reply,
            SuggestedRoute = route,
            ActionLabel = label
        };
    }
}