namespace NetStarter.Application.Settings;

public class FileStorageSettings
{
    public const string SectionName = "FileStorageSettings";
    public string Provider { get; set; } = "cloudflare";
    public int MaxFileSizeInMB { get; set; } = 10;
    public List<string> AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf", ".doc", ".docx"];
    public CloudflareSettings Cloudflare { get; set; } = new();
    public LocalStorageSettings Local { get; set; } = new();
}

public class CloudflareSettings
{
    public string AccountId { get; set; } = default!;
    public string AccessKey { get; set; } = default!;
    public string SecretKey { get; set; } = default!;
    public string BucketName { get; set; } = default!;
    public string PublicUrl { get; set; } = default!;
}

public class LocalStorageSettings
{
    public string UploadPath { get; set; } = "wwwroot/uploads";
}
