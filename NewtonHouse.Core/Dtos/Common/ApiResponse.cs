#nullable disable
using System.Collections.Generic;

namespace NewtonHouse.Core.Dtos.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
    public List<string> Errors { get; set; } = new();

    public static ApiResponse<T> Ok(T data, string message = null)
        => new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> Fail(string message, List<string> errors = null)
        => new() { Success = false, Message = message, Errors = errors ?? new() };

    public static ApiResponse<T> NotFound(string message = "Resource not found.")
        => new() { Success = false, Message = message };
}