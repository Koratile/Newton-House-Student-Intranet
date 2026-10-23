#nullable disable
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NewtonHouse.Core.Models;
using NewtonHouse.ViewModels;

namespace NewtonHouse.Controllers;

public class HomeController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager, ILogger<HomeController> logger) : Controller
{
    private readonly SignInManager<AppUser> _signInManager = signInManager;
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly ILogger<HomeController> _logger = logger;

    [HttpGet]
    public IActionResult Index() => User.Identity.IsAuthenticated ? RedirectToAction("Index", "Dashboard") : RedirectToAction("Login");

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByNameAsync(model.Username);
        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, false, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            _logger.LogInformation("{Username} signed in.", model.Username);
            return RedirectToAction("Index", "Dashboard");
        }

        ModelState.AddModelError("", "Invalid login attempt.");
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult StatusCode(int code) => View("Error", new ErrorViewModel { StatusCode = code });
}