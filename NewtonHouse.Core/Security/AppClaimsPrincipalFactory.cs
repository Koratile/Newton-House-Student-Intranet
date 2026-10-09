using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Security;

public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<User>
{
    public AppClaimsPrincipalFactory(UserManager<User> userManager, IOptions<IdentityOptions> optionsAccessor)
        : base(userManager, optionsAccessor)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(User user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        var firstname = string.IsNullOrWhiteSpace(user.Firstname) ? user.Username : user.Firstname;
        var lastname = string.IsNullOrWhiteSpace(user.Lastname) ? string.Empty : user.Lastname;
        var fullname = $"{firstname} {lastname}".Trim();

        identity.AddClaim(new Claim(Options.ClaimsIdentity.RoleClaimType, user.UserRole.ToString()));
        identity.AddClaim(new Claim(AppClaimTypes.FullName, fullname));
        identity.AddClaim(new Claim(AppClaimTypes.Firstname, firstname));
        identity.AddClaim(new Claim(AppClaimTypes.Lastname, lastname));

        if (!string.IsNullOrWhiteSpace(user.Email))
            identity.AddClaim(new Claim(Options.ClaimsIdentity.EmailClaimType, user.Email));

        return identity;
    }
}
