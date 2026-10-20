using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Security;

public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser>
{
    public AppClaimsPrincipalFactory(UserManager<AppUser> userManager, IOptions<IdentityOptions> optionsAccessor)
        : base(userManager, optionsAccessor)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        var fullname = string.IsNullOrWhiteSpace(user.FullName)
            ? user.Username
            : user.FullName;

        var firstname = string.IsNullOrWhiteSpace(user.Firstname) ? user.Username : user.Firstname;
        var lastname = user.Lastname ?? string.Empty;

        identity.AddClaim(new Claim(Options.ClaimsIdentity.RoleClaimType, user.UserRole));
        identity.AddClaim(new Claim(AppClaimTypes.FullName, fullname));
        identity.AddClaim(new Claim(AppClaimTypes.Firstname, firstname));
        identity.AddClaim(new Claim(AppClaimTypes.Lastname, lastname));

        if (!string.IsNullOrWhiteSpace(user.Email))
            identity.AddClaim(new Claim(Options.ClaimsIdentity.EmailClaimType, user.Email));

        return identity;
    }
}
