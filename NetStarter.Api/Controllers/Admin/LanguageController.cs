using NetStarter.Application.DTOs.Language;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;

namespace NetStarter.Api.Controllers.Admin;

public class LanguageController
    : CrudController<Language, LanguageDto, CreateLanguageRequest, UpdateLanguageRequest>
{
    public LanguageController(ILanguageService service) : base(service) { }
}
