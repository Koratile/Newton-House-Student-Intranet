using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Clients;
using NewtonHouse.Core.Dtos.Chatbot;

namespace NewtonHouse.Controllers;

[AllowAnonymous]
[IgnoreAntiforgeryToken]
[Route("api/chatbot")]
public class ChatbotController : Controller
{
    private readonly ApiClient _apiClient;

    public ChatbotController(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpPost]
    public async Task<IActionResult> Ask()
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(rawBody))
        {
            return BadRequest(new { reply = "Query cannot be empty." });
        }

        string? userMessage;
        try
        {
            using var jsonDoc = JsonDocument.Parse(rawBody);
            userMessage = jsonDoc.RootElement.GetProperty("message").GetString()?.Trim();
        }
        catch
        {
            return BadRequest(new { reply = "Malformed request payload." });
        }

        if (string.IsNullOrWhiteSpace(userMessage))
        {
            return BadRequest(new { reply = "Query cannot be empty." });
        }

        try
        {
            var apiResponse = await _apiClient.PostAsync<ChatbotRequestDto, ChatbotResponseDto>(
                "/api/chatbot",
                new ChatbotRequestDto { Message = userMessage });

            if (apiResponse is not null)
            {
                return Ok(apiResponse);
            }
        }
        catch
        {
            // Failsafe triggers below if the API service is unreachable
        }

        return Ok(new ChatbotResponseDto
        {
            Reply = "Assistant is momentarily unavailable. Please check the side navigation menu.",
            SuggestedRoute = "/Dashboard",
            ActionLabel = "Dashboard"
        });
    }
}