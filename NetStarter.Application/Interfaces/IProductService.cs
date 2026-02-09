using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Product;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Interfaces;

public interface IProductService
    : ICrudService<Product, ProductDto, CreateProductRequest, UpdateProductRequest>
{
    Task<ApiResponse<List<ProductDto>>> GetByCategoryAsync(Guid categoryId);
    Task<ApiResponse<ProductDto>> GetBySlugAsync(string slug);
}
