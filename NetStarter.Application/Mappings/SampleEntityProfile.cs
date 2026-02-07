using AutoMapper;
using NetStarter.Application.DTOs.SampleEntity;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class SampleEntityProfile : Profile
{
    public SampleEntityProfile()
    {
        CreateMap<SampleEntity, SampleEntityDto>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore());

        CreateMap<CreateSampleEntityRequest, SampleEntity>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore());

        CreateMap<UpdateSampleEntityRequest, SampleEntity>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<SampleEntityTranslation, SampleEntityTranslationDto>();
        CreateMap<SampleEntityTranslationDto, SampleEntityTranslation>();
    }
}
