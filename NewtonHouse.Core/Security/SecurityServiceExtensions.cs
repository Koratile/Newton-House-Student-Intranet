using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using NewtonHouse.Core.Models;
using System.Threading.RateLimiting;

namespace NewtonHouse.Core.Security;

public static class SecurityServiceExtensions
{
    public const string LoginRateLimitPolicy = "login";
    public const string AuthCookieName = "NewtonHouse.Core.Auth";
    public const string AntiforgeryCookieName = "NewtonHouse.Core.Csrf";
    public const string AntiforgeryHeaderName = "X-CSRF-TOKEN";
    public const string LoginPath = "/Login";
    public const string LogoutPath = "/Login/Logout";
    public const string AccessDeniedPath = "/Login/AccessDenied";
    public const long MaxUploadBytes = 25 * 1024 * 1024;
    public static readonly TimeSpan SessionTimeout = TimeSpan.FromMinutes(30);

    public static IServiceCollection AddAppSecurity(this IServiceCollection services, IHostEnvironment environment)
    {
        var cookieSecurePolicy = environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;

        services.AddMemoryCache();
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<LoginAttemptTracker>();
        services.TryAddScoped<IPasswordHasher<AppUser>, BCryptPasswordHasher>();
        services.TryAddScoped<IUserConfirmation<AppUser>, ActiveUserConfirmation>();

        services.AddIdentityCore<AppUser>(options =>
        {
            options.User.RequireUniqueEmail = false;
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@";
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredUniqueChars = 4;
            options.SignIn.RequireConfirmedAccount = true;
            options.Lockout.AllowedForNewUsers = false;
        })
            .AddUserStore<UserStore>()
            .AddSignInManager()
            .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>();

        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddIdentityCookies();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = AuthCookieName;
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = cookieSecurePolicy;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.LoginPath = LoginPath;
            options.LogoutPath = LogoutPath;
            options.AccessDeniedPath = AccessDeniedPath;
            options.ReturnUrlParameter = "returnUrl";
            options.ExpireTimeSpan = SessionTimeout;
            options.SlidingExpiration = true;
            options.Events = new CookieAuthenticationEvents
            {
                OnValidatePrincipal = context =>
                {
                    context.ShouldRenew = true;
                    return Task.CompletedTask;
                },
                OnRedirectToLogin = context =>
                {
                    if (IsApiRequest(context.Request))
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    }

                    var redirect = context.RedirectUri;
                    if (context.Request.Cookies.ContainsKey(AuthCookieName))
                    {
                        redirect += (redirect.Contains('?') ? "&" : "?") + "expired=true";
                    }

                    context.Response.Redirect(redirect);
                    return Task.CompletedTask;
                },
                OnRedirectToAccessDenied = context =>
                {
                    if (IsApiRequest(context.Request))
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    }

                    context.Response.Redirect(context.RedirectUri);
                    return Task.CompletedTask;
                }
            };
        });

        services.AddAntiforgery(options =>
        {
            options.Cookie.Name = AntiforgeryCookieName;
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = cookieSecurePolicy;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.HeaderName = AntiforgeryHeaderName;
        });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = (context, _) =>
            {
                var request = context.HttpContext.Request;
                if (!IsApiRequest(request))
                {
                    context.HttpContext.Response.Redirect(request.Path.StartsWithSegments(LoginPath, StringComparison.OrdinalIgnoreCase)
                        ? LoginPath + "?throttled=true"
                        : "/Home/StatusCode?code=429");
                }

                return ValueTask.CompletedTask;
            };
            options.AddPolicy(LoginRateLimitPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 60,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
        });

        services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = MaxUploadBytes;
        });

        services.AddHsts(options =>
        {
            options.MaxAge = TimeSpan.FromDays(365);
            options.IncludeSubDomains = true;
        });

        return services;
    }

    public static MvcOptions AddAppSecurityFilters(this MvcOptions options)
    {
        options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
        return options;
    }

    private static bool IsApiRequest(HttpRequest request)
        => request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase);
}