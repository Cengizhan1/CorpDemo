using Microsoft.AspNetCore.Mvc;

namespace NetStarter.Api.Controllers.Web;

public class AboutController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Hakkimizda";
        return View();
    }
}
