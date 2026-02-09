using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Product;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;

namespace NetStarter.Api.Controllers.RestApi;

public class ProductController
    : RestApiReadController<Product, ProductDto, CreateProductRequest, UpdateProductRequest>
{
    private readonly IProductService _productService;

    public ProductController(IProductService service) : base(service)
    {
        _productService = service;
    }

    [HttpGet("category/{categoryId:guid}")]
    public async Task<IActionResult> GetByCategory(Guid categoryId)
    {
        var result = await _productService.GetByCategoryAsync(categoryId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug(string slug)
    {
        var result = await _productService.GetBySlugAsync(slug);
        return StatusCode(result.StatusCode, result);
    }
}
