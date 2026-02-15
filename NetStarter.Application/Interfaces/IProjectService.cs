using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Project;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Interfaces;

public interface IProjectService
    : ICrudService<Project, ProjectDto, CreateProjectRequest, UpdateProjectRequest>
{
    Task<ApiResponse<ProjectDto>> GetBySlugAsync(string slug);
    Task<ApiResponse<PaginatedResult<ProjectDto>>> GetAllAsync(PaginationRequest request, Guid? tagId);
}
