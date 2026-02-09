using AutoMapper;
using NetStarter.Application.DTOs.Tag;
using NetStarter.Application.Helpers;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class TagProfile : Profile
{
    public TagProfile()
    {
        CreateMap<Tag, TagDto>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore());

        CreateMap<CreateTagRequest, Tag>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)));

        CreateMap<UpdateTagRequest, Tag>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<TagTranslation, TagTranslationDto>();
        CreateMap<TagTranslationDto, TagTranslation>();
    }
}
