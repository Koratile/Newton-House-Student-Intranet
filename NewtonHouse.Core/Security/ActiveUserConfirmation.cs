using Microsoft.AspNetCore.Identity;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Security;

public class ActiveUserConfirmation : IUserConfirmation<AppUser>
{
    public Task<bool> IsConfirmedAsync(UserManager<AppUser> manager, AppUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.IsActive);
    }
}
