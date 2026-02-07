using AutoMapper;
using NetStarter.Application.DTOs.Language;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Mappings;

public class LanguageProfile : Profile
{
    public LanguageProfile()
    {
        CreateMap<Language, LanguageDto>();
        CreateMap<CreateLanguageRequest, Language>();
        CreateMap<UpdateLanguageRequest, Language>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
