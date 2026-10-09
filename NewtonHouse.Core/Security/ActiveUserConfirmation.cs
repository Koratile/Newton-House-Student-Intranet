using Microsoft.AspNetCore.Identity;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Security;

public class ActiveUserConfirmation : IUserConfirmation<User>
{
    public Task<bool> IsConfirmedAsync(UserManager<User> manager, User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.IsActive);
    }
}
