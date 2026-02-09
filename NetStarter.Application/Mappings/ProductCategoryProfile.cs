using AutoMapper;
using NetStarter.Application.DTOs.ProductCategory;
using NetStarter.Application.Helpers;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class ProductCategoryProfile : Profile
{
    public ProductCategoryProfile()
    {
        CreateMap<ProductCategory, ProductCategoryDto>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore());

        CreateMap<CreateProductCategoryRequest, ProductCategory>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)));

        CreateMap<UpdateProductCategoryRequest, ProductCategory>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<ProductCategoryTranslation, ProductCategoryTranslationDto>();
        CreateMap<ProductCategoryTranslationDto, ProductCategoryTranslation>();
    }
}
