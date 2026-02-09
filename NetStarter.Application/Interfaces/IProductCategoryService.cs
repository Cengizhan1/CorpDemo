using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Interfaces;

public interface IProductCategoryService
    : ICrudService<ProductCategory, ProductCategoryDto, CreateProductCategoryRequest, UpdateProductCategoryRequest>
{
}
