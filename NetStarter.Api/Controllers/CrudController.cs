using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;
using NetStarter.Domain.Common;

namespace NetStarter.Api.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize]
public abstract class CrudController<TEntity, TDto, TCreateRequest, TUpdateRequest> : ControllerBase
    where TEntity : BaseEntity
{
    protected readonly ICrudService<TEntity, TDto, TCreateRequest, TUpdateRequest> _service;

    protected CrudController(ICrudService<TEntity, TDto, TCreateRequest, TUpdateRequest> service)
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

    [HttpPost]
    public virtual async Task<IActionResult> Create([FromBody] TCreateRequest request)
    {
        var result = await _service.CreateAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id:guid}")]
    public virtual async Task<IActionResult> Update(Guid id, [FromBody] TUpdateRequest request)
    {
        var result = await _service.UpdateAsync(id, request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id:guid}")]
    public virtual async Task<IActionResult> Delete(Guid id)
    {
        var result = await _service.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}
