using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;

namespace NetStarter.Api.Controllers.Admin;

public class ProductCategoryController
    : CrudController<ProductCategory, ProductCategoryDto, CreateProductCategoryRequest, UpdateProductCategoryRequest>
{
    public ProductCategoryController(IProductCategoryService service) : base(service) { }
}
