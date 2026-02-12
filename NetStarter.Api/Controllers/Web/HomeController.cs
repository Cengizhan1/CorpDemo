using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Web;

public class HomeController : Controller
{
    private readonly IProjectService _projectService;

    public HomeController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _projectService.GetAllAsync(new PaginationRequest { Page = 1, PageSize = 3 });

        var model = new HomeViewModel
        {
            RecentProjects = result.Data?.Items ?? []
        };

        ViewData["Title"] = "Ana Sayfa";
        return View(model);
    }
}
