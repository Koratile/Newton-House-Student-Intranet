#nullable disable
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Security;

public class UserStore : IUserPasswordStore<User>, IUserRoleStore<User>
{
    private readonly DBContext _context;

    public UserStore(DBContext context)
    {
        _context = context;
    }

    public Task<string> GetUserIdAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.UserID.ToString(CultureInfo.InvariantCulture));
    }

    public Task<string> GetUserNameAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.Username);
    }

    public Task SetUserNameAsync(User user, string userName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        user.Username = userName?.Trim();
        return Task.CompletedTask;
    }

    public Task<string> GetNormalizedUserNameAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.Username?.ToUpperInvariant());
    }

    public Task SetNormalizedUserNameAsync(User user, string normalizedName, CancellationToken cancellationToken)
        => Task.CompletedTask;

    public async Task<IdentityResult> CreateAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        cancellationToken.ThrowIfCancellationRequested();

        if (await _context.Users.AnyAsync(u => u.Username == user.Username, cancellationToken))
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "DuplicateUserName",
                Description = "That username is already taken."
            });
        }

        if (user.DateCreated == default)
            user.DateCreated = DateTime.UtcNow;

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> DeleteAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        cancellationToken.ThrowIfCancellationRequested();

        _context.Users.Remove(user);
        await _context.SaveChangesAsync(cancellationToken);
        return IdentityResult.Success;
    }

    public async Task<User> FindByIdAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!int.TryParse(userId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            return null;

        return await _context.Users.FirstOrDefaultAsync(u => u.UserID == id, cancellationToken);
    }

    public async Task<User> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(normalizedUserName))
            return null;

        // Username is stored as-is; compare case-insensitively
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username.ToUpper() == normalizedUserName.ToUpper(),
                                 cancellationToken);
    }

    public Task SetPasswordHashAsync(User user, string passwordHash, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        user.PasswordHash = passwordHash;
        return Task.CompletedTask;
    }

    public Task<string> GetPasswordHashAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.PasswordHash);
    }

    public Task<bool> HasPasswordAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(!string.IsNullOrEmpty(user.PasswordHash));
    }

    public Task AddToRoleAsync(User user, string roleName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (!TryParseRole(roleName, out var role))
            throw new InvalidOperationException($"'{roleName}' is not a valid role.");

        user.UserRole = role;
        return Task.CompletedTask;
    }

    public Task RemoveFromRoleAsync(User user, string roleName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        throw new NotSupportedException(
            "A user must always have exactly one role. Assign a new role instead.");
    }

    public Task<IList<string>> GetRolesAsync(User user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        IList<string> roles = new List<string> { user.UserRole.ToString() };
        return Task.FromResult(roles);
    }

    public Task<bool> IsInRoleAsync(User user, string roleName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(
            TryParseRole(roleName, out var role)
            && string.Equals(user.UserRole.ToString(), role.ToString(), StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IList<User>> GetUsersInRoleAsync(string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!TryParseRole(roleName, out var role))
            return new List<User>();

        var roleString = role.ToString();
        var users = await _context.Users
            .Where(u => u.UserRole.ToString() == roleString)
            .ToListAsync(cancellationToken);

        return users;
    }

    public void Dispose() => GC.SuppressFinalize(this);

    private static bool TryParseRole(string roleName, out UserRoles role)
    {
        role = default;
        return !string.IsNullOrWhiteSpace(roleName)
            && !int.TryParse(roleName, out _)
            && Enum.TryParse(roleName.Trim(), ignoreCase: true, out role)
            && Enum.IsDefined(role);
    }
}