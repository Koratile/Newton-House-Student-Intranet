using Microsoft.AspNetCore.Http;

namespace NewtonHouse.Core.Services;

public class CookieForwardHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _accessor;

    public CookieForwardHandler(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var cookies = _accessor.HttpContext?.Request.Cookies;

        if (cookies is { Count: > 0 })
        {
            var cookieHeader = string.Join("; ", cookies.Select(c => $"{c.Key}={c.Value}"));
            request.Headers.Add("Cookie", cookieHeader);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}