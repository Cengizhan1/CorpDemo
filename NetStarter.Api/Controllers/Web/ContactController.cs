using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels;

namespace NetStarter.Api.Controllers.Web;

public class ContactController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Iletisim";
        return View();
    }

    [HttpPost]
    public IActionResult Send(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Index", model);

        TempData["Success"] = "Mesajiniz basariyla gonderildi.";
        return RedirectToAction("Index");
    }
}
