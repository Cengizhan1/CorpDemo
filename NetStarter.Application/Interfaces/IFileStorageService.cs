using NetStarter.Application.DTOs.File;

namespace NetStarter.Application.Interfaces;

public interface IFileStorageService
{
    Task<FileUploadResult> UploadAsync(Stream stream, string fileName, string contentType);
    Task DeleteAsync(string filePath);
    string GetPublicUrl(string filePath);
}
