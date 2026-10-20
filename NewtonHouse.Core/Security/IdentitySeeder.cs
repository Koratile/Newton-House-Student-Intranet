using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NewtonHouse.Core.Data;
using NewtonHouse.Core.Models;

namespace NewtonHouse.Core.Security;

public class SeedUserOptions
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Fullname { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Role { get; set; } = UserRoles.Student;
}

public static class IdentitySeeder
{
    public const string SectionName = "SeedUsers";

    public static async Task SeedUsersAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentitySeeder));
        var seedUsers = configuration.GetSection(SectionName).Get<List<SeedUserOptions>>() ?? new List<SeedUserOptions>();

        if (seedUsers.Count == 0) return;

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        foreach (var seed in seedUsers)
        {
            if (string.IsNullOrWhiteSpace(seed.Username) || string.IsNullOrWhiteSpace(seed.Password))
            {
                logger.LogWarning("Skipped a seed user because the username or password is missing.");
                continue;
            }

            try
            {
                if (await userManager.FindByNameAsync(seed.Username) != null) continue;

                var fullName = string.IsNullOrWhiteSpace(seed.Fullname)
                    ? seed.Username.Trim()
                    : seed.Fullname.Trim();

                // Split "Firstname Lastname" if two words, else use the whole string as both
                var parts = fullName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var first = parts.Length > 0 ? parts[0] : seed.Username.Trim();
                var last = parts.Length > 1 ? parts[1] : string.Empty;

                var user = new AppUser
                {
                    Username = seed.Username.Trim(),
                    Firstname = first,
                    Lastname = last,
                    Email = seed.Email?.Trim(),
                    UserRole = seed.Role,
                    IsActive = true,
                    DateCreated = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(user, seed.Password);
                if (result.Succeeded)
                    logger.LogInformation("Seeded {Role} user {Username}.", seed.Role, user.Username);
                else
                    logger.LogWarning("Could not seed user {Username}: {Errors}",
                        seed.Username,
                        string.Join(" ", result.Errors.Select(e => e.Description)));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Seeding user {Username} failed.", seed.Username);
                return;
            }
        }
    }
}