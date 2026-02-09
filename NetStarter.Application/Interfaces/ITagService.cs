using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Tag;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Enums;

namespace NetStarter.Application.Interfaces;

public interface ITagService
    : ICrudService<Tag, TagDto, CreateTagRequest, UpdateTagRequest>
{
    Task<ApiResponse<List<TagDto>>> GetByModuleAsync(ModuleType moduleType);
}
