using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers;

public class HomeController : Controller
{
    [AllowAnonymous]
    public IActionResult Index()
    {
        return View();
    }

    [Authorize]
    public IActionResult Discente()
    {
        return View();
    }

    [Authorize]
    public IActionResult Docentes()
    {
        return View();
    }
}
