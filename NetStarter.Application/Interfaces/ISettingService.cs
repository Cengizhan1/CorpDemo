using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Setting;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Interfaces;

public interface ISettingService
    : ICrudService<Setting, SettingDto, CreateSettingRequest, UpdateSettingRequest>
{
    Task<ApiResponse<List<SettingDto>>> GetAllAsync();
    Task<ApiResponse<SettingDto>> GetByKeyAsync(string key);
    Task<ApiResponse<List<SettingDto>>> GetByGroupAsync(string group);
}
