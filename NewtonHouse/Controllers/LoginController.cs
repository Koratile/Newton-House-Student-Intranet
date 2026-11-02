using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Security;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class LoginController(
    SignInManager<AppUser> signInManager,
    UserManager<AppUser> userManager,
    IPasswordHasher<AppUser> passwordHasher,
    LoginAttemptTracker attempts,
    ILogger<LoginController> logger) : Controller
{
    private const string TimingGuardPassword = "NewtonHouse-Timing-Guard";
    private static string? _timingGuardHash;

    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly IPasswordHasher<AppUser> _passwordHasher = passwordHasher;
    private readonly LoginAttemptTracker _attempts = attempts;
    private readonly ILogger<LoginController> _logger = logger;

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Index(string? returnUrl = null, bool expired = false, bool throttled = false)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        ViewData["SessionExpired"] = expired;
        ViewData["Throttled"] = throttled;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityServiceExtensions.LoginRateLimitPolicy)]
    public async Task<IActionResult> Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return LoginFailed(model);
        }

        var username = model.Username.Trim();

        var lockout = _attempts.GetLockoutRemaining(username);
        if (lockout is not null)
        {
            ModelState.AddModelError(string.Empty, LockoutMessage(lockout.Value));
            return LoginFailed(model);
        }

        AppUser? user;
        try
        {
            user = await _userManager.FindByNameAsync(username);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login lookup failed for {Username}.", username);
            ModelState.AddModelError(string.Empty, "We couldn't sign you in right now. Please try again in a few minutes.");
            return LoginFailed(model);
        }

        // ✅ Handles Identity PBKDF2, BCrypt ($2a$/$2b$/$2y$) and SHA256 hex.
        // Legacy hashes are silently upgraded to Identity PBKDF2 on success.
        var passwordValid = user is not null
            ? await VerifyPasswordAsync(user, model.Password)
            : RunTimingGuard(model.Password);

        if (!passwordValid || user is null)
        {
            var attemptsLeft = _attempts.RecordFailure(username);
            _logger.LogWarning("Failed login for {Username} from {IpAddress}.", username, HttpContext.Connection.RemoteIpAddress);

            if (attemptsLeft == 0)
            {
                ModelState.AddModelError(string.Empty, LockoutMessage(LoginAttemptTracker.LockoutDuration));
            }
            else if (attemptsLeft <= 2)
            {
                ModelState.AddModelError(string.Empty, $"Incorrect username or password. {attemptsLeft} attempt{(attemptsLeft == 1 ? "" : "s")} left before your account is locked for 15 minutes.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Incorrect username or password.");
            }

            return LoginFailed(model);
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login blocked for deactivated account {Username}.", username);
            ModelState.AddModelError(string.Empty, "This account has been deactivated. Please contact the school office.");
            return LoginFailed(model);
        }

        _attempts.Reset(username);
        await _signInManager.SignInAsync(user, isPersistent: false);
        _logger.LogInformation("{Username} signed in as {Role}.", user.Username, user.UserRole);

        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var username = User.Identity?.Name;
        await _signInManager.SignOutAsync();

        if (username is not null)
        {
            _logger.LogInformation("{Username} signed out.", username);
        }

        TempData["StatusMessage"] = "You have been signed out.";
        return RedirectToAction("Index", "Login");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        ViewData["ReturnUrl"] = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return View();
    }

    // ----------------------------------------------------------------
    // PASSWORD VERIFICATION — three formats
    // ----------------------------------------------------------------

    /// <summary>
    /// Verifies a password against the current user's stored hash, supporting
    /// three formats that may coexist in dbo.AppUser.PasswordHash:
    ///   1. ASP.NET Identity PBKDF2 (v3)   — base64 string starting "AQAAAA…"
    ///   2. BCrypt                         — starts with "$2a$", "$2b$", "$2y$"
    ///   3. Plain SHA256 hex (seed data)   — 64 hex chars
    /// On successful legacy match, the stored hash is upgraded to Identity PBKDF2.
    /// </summary>
    private async Task<bool> VerifyPasswordAsync(AppUser user, string password)
    {
        var hash = user.PasswordHash;
        if (string.IsNullOrEmpty(hash)) return false;

        // 1. Identity PBKDF2 — the normal path
        if (hash.StartsWith("AQAAAA", StringComparison.Ordinal))
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }

        // 2. BCrypt — legacy staff/admin accounts
        if (hash.StartsWith("$2a$", StringComparison.Ordinal)
            || hash.StartsWith("$2b$", StringComparison.Ordinal)
            || hash.StartsWith("$2y$", StringComparison.Ordinal))
        {
            bool bcryptOk;
            try
            {
                bcryptOk = BCrypt.Net.BCrypt.Verify(password, hash);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "BCrypt verify failed for {Username}.", user.Username);
                return false;
            }

            if (bcryptOk)
            {
                await UpgradePasswordHashAsync(user, password);
                return true;
            }
            return false;
        }

        // 3. Plain SHA256 hex — SQL-seeded parents/students
        if (hash.Length == 64 && hash.All(IsHex))
        {
            var sha = Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(password)));

            if (string.Equals(sha, hash, StringComparison.OrdinalIgnoreCase))
            {
                await UpgradePasswordHashAsync(user, password);
                return true;
            }
            return false;
        }

        // Unknown hash format — fail closed
        _logger.LogWarning("Unknown password hash format for {Username}: {Prefix}",
            user.Username, hash[..Math.Min(8, hash.Length)]);
        return false;
    }

    /// <summary>
    /// Rewrites PasswordHash to a fresh ASP.NET Identity PBKDF2 hash.
    /// Called after a successful legacy-format login so subsequent logins
    /// go through <see cref="UserManager{TUser}.CheckPasswordAsync"/> only.
    /// </summary>
    private async Task UpgradePasswordHashAsync(AppUser user, string password)
    {
        try
        {
            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, password);
            await _userManager.UpdateAsync(user);
            _logger.LogInformation(
                "Upgraded legacy password hash to Identity PBKDF2 for {Username}.", user.Username);
        }
        catch (Exception ex)
        {
            // Non-fatal — the login already succeeded. Log and continue.
            _logger.LogWarning(ex, "Could not upgrade password hash for {Username}.", user.Username);
        }
    }

    // ----------------------------------------------------------------
    // HELPERS
    // ----------------------------------------------------------------

    private ViewResult LoginFailed(LoginViewModel model)
    {
        model.Password = string.Empty;
        ModelState.Remove(nameof(LoginViewModel.Password));
        return View(nameof(Index), model);
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    private bool RunTimingGuard(string password)
    {
        _timingGuardHash ??= _passwordHasher.HashPassword(new AppUser(), TimingGuardPassword);
        _passwordHasher.VerifyHashedPassword(new AppUser(), _timingGuardHash, password);
        return false;
    }

    private static string LockoutMessage(TimeSpan remaining)
    {
        var minutes = Math.Max(1, (int)Math.Ceiling(remaining.TotalMinutes));
        return $"Too many failed sign-in attempts. Please wait {minutes} minute{(minutes == 1 ? "" : "s")} and try again.";
    }

    // ✅ Helper for hex detection — char.IsHexDigit does not exist in the BCL.
    private static bool IsHex(char c) =>
        (c >= '0' && c <= '9') ||
        (c >= 'a' && c <= 'f') ||
        (c >= 'A' && c <= 'F');

    [HttpGet]
    [AllowAnonymous]
    public IActionResult StatusCode(int code)
    {
        var vm = new ErrorViewModel
        {
            StatusCode = code,
            Title = code switch
            {
                400 => "That request didn't look right",
                403 => "You don't have access",
                404 => "We couldn't find that page",
                429 => "Too many requests",
                500 => "Something went wrong",
                _ => "An error occurred"
            },
            Message = "Please try again, or contact the school office."
        };
        return View("Error", vm);
    }
}