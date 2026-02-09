using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NetStarter.Application.DTOs.Common;
using NetStarter.Application.DTOs.File;
using NetStarter.Application.Interfaces;
using NetStarter.Application.Settings;
using NetStarter.Domain.Entities;
using NetStarter.Domain.Exceptions;
using NetStarter.Domain.Interfaces;

namespace NetStarter.Application.Services;

public class FileService : IFileService
{
    private readonly IRepository<FileEntity> _repository;
    private readonly IFileStorageService _storageService;
    private readonly IMapper _mapper;
    private readonly FileStorageSettings _settings;

    public FileService(
        IRepository<FileEntity> repository,
        IFileStorageService storageService,
        IMapper mapper,
        IOptions<FileStorageSettings> settings)
    {
        _repository = repository;
        _storageService = storageService;
        _mapper = mapper;
        _settings = settings.Value;
    }

    public async Task<ApiResponse<FileEntityDto>> UploadAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !_settings.AllowedExtensions.Contains(extension))
            throw new BadRequestException($"'{extension}' uzantısı desteklenmiyor.");

        var maxSizeBytes = _settings.MaxFileSizeInMB * 1024L * 1024L;

        if (file.Length > maxSizeBytes)
            throw new BadRequestException($"Dosya boyutu {_settings.MaxFileSizeInMB} MB sınırını aşıyor.");

        using var stream = file.OpenReadStream();

        var result = await _storageService.UploadAsync(stream, file.FileName, file.ContentType);

        var entity = new FileEntity
        {
            FileName = file.FileName,
            StoredFileName = Path.GetFileName(result.FilePath),
            FilePath = result.FilePath,
            ContentType = file.ContentType,
            FileSize = result.FileSize,
            PublicUrl = result.PublicUrl,
            StorageProvider = _settings.Provider
        };

        await _repository.AddAsync(entity);
        await _repository.SaveChangesAsync();

        return ApiResponse<FileEntityDto>.Succeed(
            _mapper.Map<FileEntityDto>(entity), 201, "Dosya yüklendi.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(FileEntity), id);

        await _storageService.DeleteAsync(entity.FilePath);
        await _repository.HardDeleteAsync(id);
        await _repository.SaveChangesAsync();

        return ApiResponse<bool>.Succeed(true, message: "Dosya silindi.");
    }

    public async Task<ApiResponse<PaginatedResult<FileEntityDto>>> GetAllAsync(PaginationRequest request)
    {
        var query = _repository.Query().OrderByDescending(x => x.CreatedDate);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        var result = new PaginatedResult<FileEntityDto>
        {
            Items = _mapper.Map<List<FileEntityDto>>(items),
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };

        return ApiResponse<PaginatedResult<FileEntityDto>>.Succeed(result);
    }

    public async Task<ApiResponse<FileEntityDto>> GetByIdAsync(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException(nameof(FileEntity), id);

        return ApiResponse<FileEntityDto>.Succeed(_mapper.Map<FileEntityDto>(entity));
    }
}
