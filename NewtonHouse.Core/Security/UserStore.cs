#nullable disable
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Security;

public class UserStore(DBContext context) : IUserPasswordStore<AppUser>, IUserRoleStore<AppUser>
{
    private readonly DBContext _context = context;

    // ---------------- IUserStore ----------------

    public Task<string> GetUserIdAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.UserID.ToString(CultureInfo.InvariantCulture));
    }

    public Task<string> GetUserNameAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.Username);
    }

    public Task SetUserNameAsync(AppUser user, string userName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        user.Username = userName?.Trim();
        return Task.CompletedTask;
    }

    public Task<string> GetNormalizedUserNameAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.Username?.ToUpperInvariant());
    }

    public Task SetNormalizedUserNameAsync(AppUser user, string normalizedName, CancellationToken cancellationToken)
        => Task.CompletedTask;

    public async Task<IdentityResult> CreateAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        cancellationToken.ThrowIfCancellationRequested();

        if (await _context.AppUsers.AnyAsync(u => u.Username == user.Username, cancellationToken))
            return IdentityResult.Failed(new IdentityError
            {
                Code = "DuplicateUserName",
                Description = "That username is already taken."
            });

        if (user.DateCreated == default)
            user.DateCreated = DateTime.UtcNow;

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> UpdateAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        cancellationToken.ThrowIfCancellationRequested();

        _context.AppUsers.Update(user);
        await _context.SaveChangesAsync(cancellationToken);
        return IdentityResult.Success;
    }

    public async Task<IdentityResult> DeleteAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        cancellationToken.ThrowIfCancellationRequested();

        _context.AppUsers.Remove(user);
        await _context.SaveChangesAsync(cancellationToken);
        return IdentityResult.Success;
    }

    public async Task<AppUser> FindByIdAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!int.TryParse(userId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            return null;

        return await _context.AppUsers.FirstOrDefaultAsync(u => u.UserID == id, cancellationToken);
    }

    public async Task<AppUser> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(normalizedUserName)) return null;

        return await _context.AppUsers
     .FirstOrDefaultAsync(u => u.Username.ToUpper() == normalizedUserName.ToUpper(),
                          cancellationToken);
    }

    // ---------------- IUserPasswordStore ----------------

    public Task SetPasswordHashAsync(AppUser user, string passwordHash, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        user.PasswordHash = passwordHash;
        return Task.CompletedTask;
    }

    public Task<string> GetPasswordHashAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(user.PasswordHash);
    }

    public Task<bool> HasPasswordAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(!string.IsNullOrEmpty(user.PasswordHash));
    }

    // ---------------- IUserRoleStore ----------------

    public Task AddToRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        if (!IsValidRole(roleName))
            throw new InvalidOperationException($"'{roleName}' is not a valid role.");

        user.UserRole = roleName;
        return Task.CompletedTask;
    }

    public Task RemoveFromRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken)
        => throw new NotSupportedException(
            "A user must always have exactly one role. Assign a new role instead.");

    public Task<IList<string>> GetRolesAsync(AppUser user, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        IList<string> roles = [user.UserRole];
        return Task.FromResult(roles);
    }

    public Task<bool> IsInRoleAsync(AppUser user, string roleName, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        return Task.FromResult(
            IsValidRole(roleName)
            && string.Equals(user.UserRole, roleName, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IList<AppUser>> GetUsersInRoleAsync(string roleName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!IsValidRole(roleName)) return [];

        return await _context.AppUsers
            .Where(u => u.UserRole == roleName)
            .ToListAsync(cancellationToken);
    }

    public void Dispose() => GC.SuppressFinalize(this);

    // ---------------- helpers ----------------

    private static bool IsValidRole(string roleName)
        => !string.IsNullOrWhiteSpace(roleName)
        && UserRoles.All.Contains(roleName, StringComparer.OrdinalIgnoreCase);
}