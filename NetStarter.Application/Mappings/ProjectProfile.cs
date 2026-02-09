using AutoMapper;
using NetStarter.Application.DTOs.Project;
using NetStarter.Application.Helpers;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class ProjectProfile : Profile
{
    public ProjectProfile()
    {
        CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Image, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore());

        CreateMap<CreateProjectRequest, Project>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)));

        CreateMap<UpdateProjectRequest, Project>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.Tags, opt => opt.Ignore())
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src =>
                string.IsNullOrWhiteSpace(src.Slug)
                    ? SlugHelper.GenerateSlug(src.Name)
                    : SlugHelper.GenerateSlug(src.Slug)))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<ProjectTranslation, ProjectTranslationDto>();
        CreateMap<ProjectTranslationDto, ProjectTranslation>();

        CreateMap<ProjectImage, ProjectImageDto>()
            .ForMember(dest => dest.FileEntity, opt => opt.Ignore());
    }
}
