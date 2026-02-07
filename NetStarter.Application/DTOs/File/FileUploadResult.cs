namespace NetStarter.Application.DTOs.File;

public class FileUploadResult
{
    public string FilePath { get; set; } = default!;
    public string PublicUrl { get; set; } = default!;
    public long FileSize { get; set; }
}
