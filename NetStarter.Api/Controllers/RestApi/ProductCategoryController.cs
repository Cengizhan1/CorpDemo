using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;

namespace NetStarter.Api.Controllers.RestApi;

public class ProductCategoryController
    : RestApiReadController<ProductCategory, ProductCategoryDto, CreateProductCategoryRequest, UpdateProductCategoryRequest>
{
    public ProductCategoryController(IProductCategoryService service) : base(service) { }
}
