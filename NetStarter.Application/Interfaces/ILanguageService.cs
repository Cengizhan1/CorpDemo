using NetStarter.Application.DTOs.Language;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Interfaces;

public interface ILanguageService
    : ICrudService<Language, LanguageDto, CreateLanguageRequest, UpdateLanguageRequest>
{
}
