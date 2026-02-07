using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Controllers.RestApi;


[ApiController]
[Route("api/restapi/[controller]")]
[AllowAnonymous]
public class SettingController : ControllerBase
{
    private readonly ISettingService _service;

    public SettingController(ISettingService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationRequest request)
    {
        var result = await _service.GetAllAsync(request);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("key/{key}")]
    public async Task<IActionResult> GetByKey(string key)
    {
        var result = await _service.GetByKeyAsync(key);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("group/{group}")]
    public async Task<IActionResult> GetByGroup(string group)
    {
        var result = await _service.GetByGroupAsync(group);
        return StatusCode(result.StatusCode, result);
    }
}
