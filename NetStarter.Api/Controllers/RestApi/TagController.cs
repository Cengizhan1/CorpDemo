using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Tag;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Enums;

namespace NetStarter.Api.Controllers.RestApi;

public class TagController
    : RestApiReadController<Tag, TagDto, CreateTagRequest, UpdateTagRequest>
{
    private readonly ITagService _tagService;

    public TagController(ITagService service) : base(service)
    {
        _tagService = service;
    }

    [HttpGet("module/{moduleType}")]
    public async Task<IActionResult> GetByModule(ModuleType moduleType)
    {
        var result = await _tagService.GetByModuleAsync(moduleType);
        return StatusCode(result.StatusCode, result);
    }
}
