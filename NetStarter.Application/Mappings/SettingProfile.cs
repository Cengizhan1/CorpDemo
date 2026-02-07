using AutoMapper;
using NetStarter.Application.DTOs.Setting;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class SettingProfile : Profile
{
    public SettingProfile()
    {
        CreateMap<Setting, SettingDto>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore());

        CreateMap<CreateSettingRequest, Setting>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore());

        CreateMap<UpdateSettingRequest, Setting>()
            .ForMember(dest => dest.Translations, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<SettingTranslation, SettingTranslationDto>();
        CreateMap<SettingTranslationDto, SettingTranslation>();
    }
}
