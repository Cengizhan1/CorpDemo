using NetStarter.Application.DTOs.Common;
using NetStarter.Domain.Common;

namespace NetStarter.Application.Interfaces;

public interface ICrudService<TEntity, TDto, TCreateRequest, TUpdateRequest>
    where TEntity : BaseEntity
{
    Task<ApiResponse<TDto>> GetByIdAsync(Guid id);
    Task<ApiResponse<PaginatedResult<TDto>>> GetAllAsync(PaginationRequest request);
    Task<ApiResponse<TDto>> CreateAsync(TCreateRequest request);
    Task<ApiResponse<TDto>> UpdateAsync(Guid id, TUpdateRequest request);
    Task<ApiResponse<bool>> DeleteAsync(Guid id);
}
