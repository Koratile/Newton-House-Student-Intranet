using System.Security.Claims;
using FluentAssertions;
using NewtonHouse.Core.Security;

namespace NewtonHouse.Tests.Security;

public class ClaimsPrincipalExtensionsTests
{
    private static ClaimsPrincipal Principal(params Claim[] claims)
    {
        var identity = new ClaimsIdentity(claims, "TestAuth");
        return new ClaimsPrincipal(identity);
    }

    [Fact]
    public void GetDisplayName_ReturnsFullNameFromClaims()
    {
        var user = Principal(
            new Claim(AppClaimTypes.FullName, "Jane Smith"),
            new Claim(ClaimTypes.Name, "jsmith"));

        user.GetDisplayName().Should().Be("Jane Smith");
    }

    [Fact]
    public void GetDisplayName_FallsBackToIdentityName()
    {
        var user = Principal(new Claim(ClaimTypes.Name, "jsmith"));

        user.GetDisplayName().Should().Be("jsmith");
    }

    [Fact]
    public void GetDisplayName_FallsBackToUser_WhenNoClaims()
    {
        var user = Principal();

        user.GetDisplayName().Should().Be("User");
    }

    [Theory]
    [InlineData("Jane Smith", "JS")]
    [InlineData("Madonna", "M")]
    [InlineData("Jean Claude Van Damme", "JD")]
    public void GetInitials_ExtractsCorrectly(string fullName, string expected)
    {
        var user = Principal(new Claim(AppClaimTypes.FullName, fullName));

        user.GetInitials().Should().Be(expected);
    }

    [Fact]
    public void GetInitials_ReturnsU_WhenNoUsefulNameIsAvailable()
    {
        // No claims at all → GetDisplayName falls back to "User" → "U".
        var user = Principal();

        user.GetInitials().Should().Be("U");
    }

    [Fact]
    public void GetRole_ReturnsRoleClaim()
    {
        var user = Principal(new Claim(ClaimTypes.Role, "Admin"));

        user.GetRole().Should().Be("Admin");
    }

    [Fact]
    public void GetRole_ReturnsNull_WhenNoRole()
    {
        var user = Principal();

        user.GetRole().Should().BeNull();
    }

    [Fact]
    public void GetUserId_ParsesIntFromNameIdentifier()
    {
        var user = Principal(new Claim(ClaimTypes.NameIdentifier, "42"));

        user.GetUserId().Should().Be(42);
    }

    [Fact]
    public void GetUserId_ReturnsNull_WhenNotParseable()
    {
        var user = Principal(new Claim(ClaimTypes.NameIdentifier, "not-a-number"));

        user.GetUserId().Should().BeNull();
    }

    [Fact]
    public void GetUserId_ReturnsNull_WhenClaimMissing()
    {
        var user = Principal();

        user.GetUserId().Should().BeNull();
    }
}