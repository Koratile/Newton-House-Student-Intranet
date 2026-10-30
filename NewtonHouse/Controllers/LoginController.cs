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

        var passwordValid = user is not null
            ? await _userManager.CheckPasswordAsync(user, model.Password)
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