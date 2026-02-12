using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Product;
using NetStarter.Application.DTOs.ProductCategory;

namespace NetStarter.Api.ViewModels;

public class ProductsViewModel
{
    public List<ProductCategoryDto> Categories { get; set; } = [];
    public PaginatedResult<ProductDto> Products { get; set; } = new();
    public Guid? SelectedCategoryId { get; set; }
}
