#nullable disable
using System.Net;
using System.Text.Json;
using NewtonHouse.Core.Dtos.Common;

namespace NewtonHouse.Api.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = ApiResponse<object>.Fail("A server error occurred. Please try again.");
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}