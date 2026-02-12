using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels.Admin;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin")]
public class DashboardController : Controller
{
    private readonly IProjectService _projectService;
    private readonly IProductService _productService;
    private readonly IProductCategoryService _categoryService;
    private readonly IGalleryService _galleryService;
    private readonly ITagService _tagService;
    private readonly ISettingService _settingService;
    private readonly ILanguageService _languageService;
    private readonly IFileService _fileService;

    public DashboardController(
        IProjectService projectService,
        IProductService productService,
        IProductCategoryService categoryService,
        IGalleryService galleryService,
        ITagService tagService,
        ISettingService settingService,
        ILanguageService languageService,
        IFileService fileService)
    {
        _projectService = projectService;
        _productService = productService;
        _categoryService = categoryService;
        _galleryService = galleryService;
        _tagService = tagService;
        _settingService = settingService;
        _languageService = languageService;
        _fileService = fileService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var req = new PaginationRequest { Page = 1, PageSize = 1 };

        var projects = await _projectService.GetAllAsync(req);
        var products = await _productService.GetAllAsync(req);
        var categories = await _categoryService.GetAllAsync(req);
        var galleries = await _galleryService.GetAllAsync(req);
        var tags = await _tagService.GetAllAsync(req);
        var settings = await _settingService.GetAllAsync();
        var languages = await _languageService.GetAllAsync(req);
        var files = await _fileService.GetAllAsync(req);

        var model = new AdminDashboardViewModel
        {
            ProjectCount = projects.Data?.TotalCount ?? 0,
            ProductCount = products.Data?.TotalCount ?? 0,
            CategoryCount = categories.Data?.TotalCount ?? 0,
            GalleryCount = galleries.Data?.TotalCount ?? 0,
            TagCount = tags.Data?.TotalCount ?? 0,
            SettingCount = settings.Data?.Count ?? 0,
            LanguageCount = languages.Data?.TotalCount ?? 0,
            FileCount = files.Data?.TotalCount ?? 0
        };

        ViewData["Title"] = "Dashboard";
        return View(model);
    }
}
