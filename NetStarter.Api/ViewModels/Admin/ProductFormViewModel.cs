using NetStarter.Application.DTOs.File;
using NetStarter.Application.DTOs.Product;
using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Application.DTOs.Tag;

namespace NetStarter.Api.ViewModels.Admin;

public class ProductFormViewModel
{
    public ProductDto? Product { get; set; }
    public List<ProductCategoryDto> Categories { get; set; } = [];
    public List<TagDto> Tags { get; set; } = [];
    public List<FileEntityDto> Files { get; set; } = [];
    public List<Guid> SelectedTagIds { get; set; } = [];
}
