using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.Gallery;
using NetStarter.Domain.Entities;

namespace NetStarter.Application.Interfaces;

public interface IGalleryService
    : ICrudService<Gallery, GalleryDto, CreateGalleryRequest, UpdateGalleryRequest>
{
    Task<ApiResponse<GalleryDto>> GetBySlugAsync(string slug);
    Task<ApiResponse<List<GalleryDto>>> GetByTagAsync(Guid tagId);
}
