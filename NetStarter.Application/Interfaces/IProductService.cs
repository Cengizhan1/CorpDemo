using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Product;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Interfaces;

public interface IProductService
    : ICrudService<Product, ProductDto, CreateProductRequest, UpdateProductRequest>
{
    Task<ApiResponse<PaginatedResult<ProductDto>>> GetAllAsync(PaginationRequest request, Guid? categoryId);
    Task<ApiResponse<ProductDto>> GetBySlugAsync(string slug);
}
