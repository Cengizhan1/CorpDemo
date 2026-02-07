using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using NetStarter.Application.DTOs.File;
using NetStarter.Application.Interfaces;
using NetStarter.Application.Settings;

namespace NetStarter.Infrastructure.Services;

public class CloudflareR2StorageService : IFileStorageService
{
    private readonly IAmazonS3 _s3Client;
    private readonly CloudflareSettings _settings;

    public CloudflareR2StorageService(IOptions<FileStorageSettings> settings)
    {
        _settings = settings.Value.Cloudflare;

        var config = new AmazonS3Config
        {
            ServiceURL = $"https://{_settings.AccountId}.r2.cloudflarestorage.com",
            ForcePathStyle = true
        };

        _s3Client = new AmazonS3Client(
            _settings.AccessKey,
            _settings.SecretKey,
            config);
    }

    public async Task<FileUploadResult> UploadAsync(Stream stream, string fileName, string contentType)
    {
        var now = DateTime.UtcNow;
        var storedFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var filePath = $"uploads/{now:yyyy}/{now:MM}/{storedFileName}";

        var request = new PutObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = filePath,
            InputStream = stream,
            ContentType = contentType
        };

        await _s3Client.PutObjectAsync(request);

        return new FileUploadResult
        {
            FilePath = filePath,
            PublicUrl = GetPublicUrl(filePath),
            FileSize = stream.Length
        };
    }

    public async Task DeleteAsync(string filePath)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = filePath
        };

        await _s3Client.DeleteObjectAsync(request);
    }

    public string GetPublicUrl(string filePath)
    {
        return $"{_settings.PublicUrl.TrimEnd('/')}/{filePath}";
    }
}
