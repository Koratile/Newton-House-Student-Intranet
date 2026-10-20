using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using NewtonHouse.Core.Models;
using NewtonHouse.Core.Security;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class SettingsController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ILogger<SettingsController> _logger;

    public SettingsController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ILogger<SettingsController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return await ForceSignOut();
        }

        return View(BuildModel(user, new ChangePasswordViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(SecurityServiceExtensions.LoginRateLimitPolicy)]
    public async Task<IActionResult> ChangePassword([Bind(Prefix = nameof(SettingsViewModel.ChangePassword))] ChangePasswordViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return await ForceSignOut();
        }

        if (ModelState.IsValid && string.Equals(model.CurrentPassword, model.NewPassword, StringComparison.Ordinal))
        {
            ModelState.AddModelError($"{nameof(SettingsViewModel.ChangePassword)}.{nameof(ChangePasswordViewModel.NewPassword)}", "Your new password must be different from your current password.");
        }

        if (ModelState.IsValid)
        {
            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                _logger.LogInformation("{Username} changed their password.", user.Username);
                TempData.SetStatus("Your password has been changed.");
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                var key = error.Code == "PasswordMismatch"
                    ? $"{nameof(SettingsViewModel.ChangePassword)}.{nameof(ChangePasswordViewModel.CurrentPassword)}"
                    : $"{nameof(SettingsViewModel.ChangePassword)}.{nameof(ChangePasswordViewModel.NewPassword)}";
                var message = error.Code == "PasswordMismatch" ? "Your current password is incorrect." : error.Description;
                ModelState.AddModelError(key, message);
            }

            _logger.LogWarning("Password change failed for {Username}.", user.Username);
        }

        model.CurrentPassword = string.Empty;
        model.NewPassword = string.Empty;
        model.ConfirmPassword = string.Empty;
        foreach (var key in ModelState.Keys.Where(k => k.StartsWith(nameof(SettingsViewModel.ChangePassword) + ".", StringComparison.Ordinal)).ToList())
        {
            ModelState[key]!.RawValue = null;
            ModelState[key]!.AttemptedValue = null;
        }

        return View(nameof(Index), BuildModel(user, model));
    }

    private static SettingsViewModel BuildModel(AppUser user, ChangePasswordViewModel changePassword) => new()
    {
        DisplayName = string.IsNullOrWhiteSpace(user.Firstname) ? user.Username : user.Firstname,
        Username = user.Username,
        Email = user.Email,
        Role = user.UserRole.ToString(),
        MemberSince = user.DateCreated == default ? null : user.DateCreated,
        ChangePassword = changePassword
    };

    private async Task<IActionResult> ForceSignOut()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Login", new { expired = true });
    }
}
