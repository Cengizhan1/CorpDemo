using Microsoft.Extensions.Options;
using NetStarter.Application.DTOs.File;
using NetStarter.Application.Interfaces;
using NetStarter.Application.Settings;

namespace NetStarter.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly LocalStorageSettings _settings;

    public LocalFileStorageService(IOptions<FileStorageSettings> settings)
    {
        _settings = settings.Value.Local;
    }

    public async Task<FileUploadResult> UploadAsync(Stream stream, string fileName, string contentType)
    {
        var now = DateTime.UtcNow;
        var storedFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var relativePath = $"uploads/{now:yyyy}/{now:MM}/{storedFileName}";
        var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

        var directory = Path.GetDirectoryName(absolutePath)!;
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        await using var fileStream = new FileStream(absolutePath, FileMode.Create);
        await stream.CopyToAsync(fileStream);

        return new FileUploadResult
        {
            FilePath = relativePath,
            PublicUrl = GetPublicUrl(relativePath),
            FileSize = stream.Length
        };
    }

    public Task DeleteAsync(string filePath)
    {
        var absolutePath = Path.Combine(
            Directory.GetCurrentDirectory(), "wwwroot", filePath);

        if (File.Exists(absolutePath))
            File.Delete(absolutePath);

        return Task.CompletedTask;
    }

    public string GetPublicUrl(string filePath)
    {
        return $"/{filePath}";
    }
}
