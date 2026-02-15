using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly IProductCategoryService _productCategoryService;

    public ProductsController(IProductService productService, IProductCategoryService productCategoryService)
    {
        _productService = productService;
        _productCategoryService = productCategoryService;
    }

    public async Task<IActionResult> Index([FromQuery] PaginationRequest pagination, Guid? categoryId)
    {
        var categoriesResult = await _productCategoryService.GetAllAsync(new PaginationRequest { PageSize = 50 });
        var result = await _productService.GetAllAsync(pagination, categoryId);

        var model = new ProductsViewModel
        {
            Categories = categoriesResult.Data?.Items ?? [],
            Products = result.Data ?? new PaginatedResult<Application.DTOs.Product.ProductDto>(),
            SelectedCategoryId = categoryId
        };

        ViewData["Title"] = "Urunler";
        return View(model);
    }

    [Route("[controller]/{slug}")]
    public async Task<IActionResult> Detail(string slug)
    {
        var result = await _productService.GetBySlugAsync(slug);

        if (result.Data == null)
            return NotFound();

        ViewData["Title"] = result.Data.Name;
        return View(result.Data);
    }
}
