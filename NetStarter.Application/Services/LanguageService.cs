using AutoMapper;
using NetStarter.Application.DTOs.Language;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Interfaces;

namespace NetStarter.Application.Services;

public class LanguageService
    : CrudService<Language, LanguageDto, CreateLanguageRequest, UpdateLanguageRequest>,
      ILanguageService
{
    public LanguageService(
        IRepository<Language> repository,
        IMapper mapper,
        IServiceProvider serviceProvider,
        ILanguageContext languageContext)
        : base(repository, mapper, serviceProvider, languageContext) { }
}
