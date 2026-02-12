using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin/[controller]")]
public class CategoryManagementController : Controller
{
    private readonly IProductCategoryService _categoryService;

    public CategoryManagementController(IProductCategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _categoryService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 20 });
        ViewData["Title"] = "Kategoriler";
        return View(result.Data ?? new PaginatedResult<ProductCategoryDto>());
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Yeni Kategori";
        return View(new CreateProductCategoryRequest());
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateProductCategoryRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Yeni Kategori";
            return View(request);
        }

        var result = await _categoryService.CreateAsync(request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Kategori oluşturulurken hata oluştu.";
            ViewData["Title"] = "Yeni Kategori";
            return View(request);
        }

        TempData["Success"] = "Kategori başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _categoryService.GetByIdAsync(id);
        if (result.Data == null) return NotFound();

        var model = new UpdateProductCategoryRequest
        {
            Name = result.Data.Name,
            Description = result.Data.Description,
            DescriptionShort = result.Data.DescriptionShort,
            Icon = result.Data.Icon,
            DisplayOrder = result.Data.DisplayOrder,
            Slug = result.Data.Slug,
            MetaTitle = result.Data.MetaTitle,
            MetaDescription = result.Data.MetaDescription
        };

        ViewData["Title"] = "Kategori Düzenle";
        ViewData["EntityId"] = id;
        return View(model);
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, UpdateProductCategoryRequest request)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Kategori Düzenle";
            ViewData["EntityId"] = id;
            return View(request);
        }

        var result = await _categoryService.UpdateAsync(id, request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Kategori güncellenirken hata oluştu.";
            ViewData["Title"] = "Kategori Düzenle";
            ViewData["EntityId"] = id;
            return View(request);
        }

        TempData["Success"] = "Kategori başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _categoryService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Kategori başarıyla silindi." : "Kategori silinirken hata oluştu.";
        return RedirectToAction("Index");
    }
}
