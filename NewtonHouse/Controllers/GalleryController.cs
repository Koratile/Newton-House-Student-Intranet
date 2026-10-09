using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NewtonHouse.Controllers;

[Authorize]
public class GalleryController : Controller
{
    public IActionResult Index() => View();
}
