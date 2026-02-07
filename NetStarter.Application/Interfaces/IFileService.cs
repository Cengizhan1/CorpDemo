using Microsoft.AspNetCore.Http;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.File;

namespace NetStarter.Application.Interfaces;

public interface IFileService
{
    Task<ApiResponse<FileEntityDto>> UploadAsync(IFormFile file);
    Task<ApiResponse<bool>> DeleteAsync(Guid id);
    Task<ApiResponse<PaginatedResult<FileEntityDto>>> GetAllAsync(PaginationRequest request);
    Task<ApiResponse<FileEntityDto>> GetByIdAsync(Guid id);
}
