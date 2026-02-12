using Microsoft.AspNetCore.Mvc;
using NetStarter.Api.ViewModels;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.Web;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly IProductCategoryService _productCategoryService;

    public ProductsController(IProductService productService, IProductCategoryService productCategoryService)
    {
        _productService = productService;
        _productCategoryService = productCategoryService;
    }

    public async Task<IActionResult> Index(Guid? categoryId, int page = 1)
    {
        var categoriesResult = await _productCategoryService.GetAllAsync(new PaginationRequest { Page = 1, PageSize = 50 });

        PaginatedResult<Application.DTOs.Product.ProductDto> products;

        if (categoryId.HasValue)
        {
            var catProducts = await _productService.GetByCategoryAsync(categoryId.Value);
            products = new PaginatedResult<Application.DTOs.Product.ProductDto>
            {
                Items = catProducts.Data ?? [],
                TotalCount = catProducts.Data?.Count ?? 0,
                Page = 1,
                PageSize = 50
            };
        }
        else
        {
            var result = await _productService.GetAllAsync(new PaginationRequest { Page = page, PageSize = 12 });
            products = result.Data ?? new PaginatedResult<Application.DTOs.Product.ProductDto>();
        }

        var model = new ProductsViewModel
        {
            Categories = categoriesResult.Data?.Items ?? [],
            Products = products,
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
