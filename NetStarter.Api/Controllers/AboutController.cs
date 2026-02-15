using Microsoft.AspNetCore.Mvc;

namespace NetStarter.Api.Controllers;

public class AboutController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Hakkimizda";
        return View();
    }
}
