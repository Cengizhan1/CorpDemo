using AutoMapper;
using NetStarter.Application.DTOs.Product;
using NetStarter.Application.Helpers;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.Image, opt => opt.Ignore())
            .ForMember(dest => dest.Pdf, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore());

        CreateMap<CreateProductRequest, Product>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)));

        CreateMap<UpdateProductRequest, Product>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<ProductTranslation, ProductTranslationDto>();
        CreateMap<ProductTranslationDto, ProductTranslation>();

        CreateMap<ProductImage, ProductImageDto>()
            .ForMember(dest => dest.FileEntity, opt => opt.Ignore());
    }
}
