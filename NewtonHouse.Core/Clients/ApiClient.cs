#nullable disable
using System.Net.Http.Json;
using NewtonHouse.Core.Dtos.Common;

namespace NewtonHouse.Core.Clients;

public class ApiClient(HttpClient http)
{
    private readonly HttpClient _http = http;

    public async Task<T> GetAsync<T>(string path)
    {
        var r = await _http.GetAsync(path);
        await EnsureSuccessAsync(r);

        var env = await r.Content.ReadFromJsonAsync<ApiResponse<T>>();
        return env is null ? default : env.Data;
    }

    public async Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body)
    {
        var r = await _http.PostAsJsonAsync(path, body);
        await EnsureSuccessAsync(r);

        var env = await r.Content.ReadFromJsonAsync<ApiResponse<TResponse>>();
        return env is null ? default : env.Data;
    }

    public async Task<bool> PostMultipartAsync(string path, MultipartFormDataContent content)
    {
        var response = await _http.PostAsync(path, content);
        return response.IsSuccessStatusCode;
    }

    public async Task PutAsync<TRequest>(string path, TRequest body)
    {
        var r = await _http.PutAsJsonAsync(path, body);
        await EnsureSuccessAsync(r);
    }

    public async Task DeleteAsync(string path)
    {
        var r = await _http.DeleteAsync(path);
        await EnsureSuccessAsync(r);
    }

    // =========================================================
    // HELPER: Extract the real error message from the API
    // =========================================================
    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        string errorMessage = $"API Error: {response.StatusCode}";

        try
        {
            // Try to read the ApiResponse wrapper to get the message
            var body = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(body))
            {
                // If it's a JSON ApiResponse
                if (body.TrimStart().StartsWith("{"))
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("message", out var msgProp))
                    {
                        errorMessage = msgProp.GetString();
                    }
                    else if (doc.RootElement.TryGetProperty("title", out var titleProp))
                    {
                        errorMessage = titleProp.GetString(); // ASP.NET Core ProblemDetails
                    }
                }
                else
                {
                    errorMessage = body; // Raw string error
                }
            }
        }
        catch
        {
            // Fallback if parsing fails
        }

        throw new HttpRequestException(errorMessage);
    }
}