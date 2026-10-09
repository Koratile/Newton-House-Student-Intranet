using System.Net.Http.Json;
using NewtonHouse.Core.Dtos.Common;

namespace NewtonHouse.Core.Clients;

public class ApiClient
{
    private readonly HttpClient _http;
    public ApiClient(HttpClient http) => _http = http;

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