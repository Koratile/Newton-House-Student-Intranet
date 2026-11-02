using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace NewtonHouse.Middleware;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Prevent Clickjacking
        context.Response.Headers.Append("X-Frame-Options", "DENY");

        // 2. Prevent MIME-sniffing
        context.Response.Headers.Append("X-Content-EventType-Options", "nosniff");

        // 3. Referrer Policy
        context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");

        // 4. Content Security Policy (The fix for your error)
        // We added 'unsafe-inline' to script-src so your Dashboard scripts can run.
        var csp = "default-src 'self'; " +
                  "script-src 'self' 'unsafe-inline' https://cdnjs.cloudflare.com; " +
                  "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
                  "font-src 'self' https://fonts.gstatic.com; " +
                  "img-src 'self' data: https:; " +          // gallery photos are stored as external https URLs
                  "media-src 'self' https:; " +              // gallery videos / podcasts
                  "frame-src https://www.google.com https://maps.google.com https://www.youtube-nocookie.com; " + // campus map embed
                  "connect-src 'self' https://newtonhouse-api-fae2h7d7ezb5arfn.southafricanorth-01.azurewebsites.net wss://newtonhouse-api-fae2h7d7ezb5arfn.southafricanorth-01.azurewebsites.net;";

        context.Response.Headers.Append("Content-Security-Policy", csp);

        await _next(context);
    }
}