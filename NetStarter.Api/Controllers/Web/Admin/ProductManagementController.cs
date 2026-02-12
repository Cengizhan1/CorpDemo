using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels.Admin;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Product;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Enums;

namespace NetStarter.Api.Controllers.Web.Admin;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminScheme")]
[Route("admin/[controller]")]
public class ProductManagementController : Controller
{
    private readonly IProductService _productService;
    private readonly IProductCategoryService _categoryService;
    private readonly ITagService _tagService;
    private readonly IFileService _fileService;

    public ProductManagementController(
        IProductService productService,
        IProductCategoryService categoryService,
        ITagService tagService,
        IFileService fileService)
    {
        _productService = productService;
        _categoryService = categoryService;
        _tagService = tagService;
        _fileService = fileService;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var result = await _productService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 20 });
        ViewData["Title"] = "Ürünler";
        return View(result.Data ?? new PaginatedResult<ProductDto>());
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var model = await BuildProductFormAsync();
        ViewData["Title"] = "Yeni Ürün";
        return View(model);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateProductRequest request, List<Guid> SelectedTagIds)
    {
        if (!ModelState.IsValid)
        {
            var model = await BuildProductFormAsync();
            ViewData["Title"] = "Yeni Ürün";
            return View(model);
        }

        request.TagIds = SelectedTagIds;
        var result = await _productService.CreateAsync(request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Ürün oluşturulurken hata oluştu.";
            var model = await BuildProductFormAsync();
            ViewData["Title"] = "Yeni Ürün";
            return View(model);
        }

        TempData["Success"] = "Ürün başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _productService.GetByIdAsync(id);
        if (result.Data == null) return NotFound();

        var model = await BuildProductFormAsync();
        model.Product = result.Data;
        model.SelectedTagIds = result.Data.Tags?.Select(t => t.Id).ToList() ?? [];

        ViewData["Title"] = "Ürün Düzenle";
        ViewData["EntityId"] = id;
        return View(model);
    }

    [HttpPost("edit/{id}")]
    public async Task<IActionResult> Edit(Guid id, UpdateProductRequest request, List<Guid> SelectedTagIds)
    {
        if (!ModelState.IsValid)
        {
            var model = await BuildProductFormAsync();
            ViewData["Title"] = "Ürün Düzenle";
            ViewData["EntityId"] = id;
            return View(model);
        }

        request.TagIds = SelectedTagIds;
        var result = await _productService.UpdateAsync(id, request);
        if (!result.Success)
        {
            TempData["Error"] = result.Message ?? "Ürün güncellenirken hata oluştu.";
            var model = await BuildProductFormAsync();
            ViewData["Title"] = "Ürün Düzenle";
            ViewData["EntityId"] = id;
            return View(model);
        }

        TempData["Success"] = "Ürün başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _productService.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "Ürün başarıyla silindi." : "Ürün silinirken hata oluştu.";
        return RedirectToAction("Index");
    }

    private async Task<ProductFormViewModel> BuildProductFormAsync()
    {
        var categories = await _categoryService.GetAllAsync(new PaginationRequest { Page = 1, PageSize = 50 });
        var tags = await _tagService.GetByModuleAsync(ModuleType.Product);
        var files = await _fileService.GetAllAsync(new PaginationRequest { Page = 1, PageSize = 50 });

        return new ProductFormViewModel
        {
            Categories = categories.Data?.Items ?? [],
            Tags = tags.Data ?? [],
            Files = files.Data?.Items ?? []
        };
    }
}
