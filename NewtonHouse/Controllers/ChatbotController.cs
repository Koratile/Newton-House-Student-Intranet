using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;

namespace NewtonHouse.Controllers;

[ApiController]
[Route("api/chatbot")]
[AllowAnonymous]
[IgnoreAntiforgeryToken]
public class ChatbotController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _clientFactory;
    private readonly DBContext _db;

    public ChatbotController(
        IConfiguration config,
        IHttpClientFactory clientFactory,
        DBContext db)
    {
        _config = config;
        _clientFactory = clientFactory;
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Ask()
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(rawBody))
            return BadRequest(new { reply = "Query cannot be empty." });

        string userMessage;
        try
        {
            using var jsonDoc = JsonDocument.Parse(rawBody);
            userMessage = jsonDoc.RootElement.GetProperty("message").GetString()!.Trim();
        }
        catch
        {
            return BadRequest(new { reply = "Malformed request payload." });
        }

        if (string.IsNullOrWhiteSpace(userMessage))
            return BadRequest(new { reply = "Query cannot be empty." });

        var apiKey = _config["Gemini:ApiKey"];

        // 1. RAG: Retrieve contextual student data for the logged-in user
        string studentContext = "User is not currently logged in as a student.";
        var username = User.Identity?.Name;

        if (!string.IsNullOrEmpty(username))
        {
            try
            {
                var student = await _db.Students
                    .AsNoTracking()
                    .Include(s => s.User)
                    .Include(s => s.AssessmentResults)
                        .ThenInclude(r => r.Assessment)
                            .ThenInclude(a => a.Subject)
                    .FirstOrDefaultAsync(s => s.User.Username == username);

                if (student != null)
                {
                    var resultsSummary = student.AssessmentResults
                        .Take(5)
                        .Select(r => $"{r.Assessment.Subject.Description}: {r.Assessment.AssessmentName} - Mark: {r.Mark}/{r.Assessment.TotalMarks}")
                        .ToList();

                    studentContext = $"Student Name: {student.User.FullName}\n" +
                                     $"Recent Assessment Marks:\n" +
                                     (resultsSummary.Any() ? string.Join("\n", resultsSummary) : "No graded assessments recorded yet.");
                }
            }
            catch
            {
                // Failsafe if DB query is temporarily unreachable
            }
        }

        // 2. Offline / Grading fallback
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("YOUR_"))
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

            return Ok(new { reply, suggestedRoute = route, actionLabel = label });
        }

        // 3. Live Gemini API Call with dynamic RAG context
        var client = _clientFactory.CreateClient();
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
                return Ok(new { reply = "Navigation assistant is currently offline.", suggestedRoute = "/Dashboard", actionLabel = "Dashboard" });
            }

            using var resDoc = await response.Content.ReadFromJsonAsync<JsonDocument>();
            var content = resDoc?.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return Content(content ?? "{\"reply\":\"Navigation is available on the main menu.\"}", "application/json");
        }
        catch
        {
            return Ok(new { reply = "Assistant is momentarily unavailable. Please check the side navigation menu." });
        }
    }
}