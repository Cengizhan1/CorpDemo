using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Common;

namespace NetStarter.Api.Controllers;

[ApiController]
[Route("api/restapi/[controller]")]
[AllowAnonymous]
public abstract class RestApiReadController<TEntity, TDto, TCreateRequest, TUpdateRequest> : ControllerBase
    where TEntity : BaseEntity
{
    protected readonly ICrudService<TEntity, TDto, TCreateRequest, TUpdateRequest> _service;

    protected RestApiReadController(ICrudService<TEntity, TDto, TCreateRequest, TUpdateRequest> service)
    {
        _service = service;
    }

    [HttpGet]
    public virtual async Task<IActionResult> GetAll([FromQuery] PaginationRequest request)
    {
        var result = await _service.GetAllAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id:guid}")]
    public virtual async Task<IActionResult> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}
