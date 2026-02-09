using AutoMapper;
using NetStarter.Application.DTOs.Gallery;
using NetStarter.Application.Helpers;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class GalleryProfile : Profile
{
    public GalleryProfile()
    {
        CreateMap<Gallery, GalleryDto>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Image, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore());

        CreateMap<CreateGalleryRequest, Gallery>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)));

        CreateMap<UpdateGalleryRequest, Gallery>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<GalleryTranslation, GalleryTranslationDto>();
        CreateMap<GalleryTranslationDto, GalleryTranslation>();

        CreateMap<GalleryImage, GalleryImageDto>()
            .ForMember(dest => dest.FileEntity, opt => opt.Ignore());
    }
}
