using System.Security.Claims;

namespace NewtonHouse.Core.Security;

public static class AppClaimTypes
{

    public const string FullName = "newtonhouse:fullname";
    public const string Firstname = "newtonhouse:firstname";
    public const string Lastname = "newtonhouse:lastname";
}

public static class ClaimsPrincipalExtensions
{
    public static string GetDisplayName(this ClaimsPrincipal principal)
    {
        var fullName = principal.FindFirstValue(AppClaimTypes.FullName);
        if (!string.IsNullOrWhiteSpace(fullName))
        {
            return fullName;
        }

        return principal.Identity?.Name ?? "User";
    }

    public static string GetInitials(this ClaimsPrincipal principal)
    {
        var parts = principal.GetDisplayName()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0)
        {
            return "?";
        }

        var first = char.ToUpperInvariant(parts[0][0]);
        return parts.Length == 1
            ? first.ToString()
            : string.Concat(first, char.ToUpperInvariant(parts[^1][0]));
    }

    public static string? GetRole(this ClaimsPrincipal principal)
        => principal.FindFirstValue(ClaimTypes.Role);

    public static int? GetUserId(this ClaimsPrincipal principal)
        => int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
}
