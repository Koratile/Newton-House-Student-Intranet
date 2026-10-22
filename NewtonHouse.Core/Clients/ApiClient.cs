using System.Net.Http.Json;
using NewtonHouse.Core.Dtos.Common;

namespace NewtonHouse.Core.Clients;

public class ApiClient(HttpClient http)
{
    private readonly HttpClient _http = http;

    public async Task<T?> GetAsync<T>(string path)
    {
        var r = await _http.GetAsync(path);
        r.EnsureSuccessStatusCode();
        var env = await r.Content.ReadFromJsonAsync<ApiResponse<T>>();
        return env is null ? default : env.Data;
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string path, TRequest body)
    {
        var r = await _http.PostAsJsonAsync(path, body);
        r.EnsureSuccessStatusCode();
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
        r.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string path)
    {
        var r = await _http.DeleteAsync(path);
        r.EnsureSuccessStatusCode();
    }
}