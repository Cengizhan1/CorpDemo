namespace NetStarter.Application.DTOs.File;

public class FileEntityDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = default!;
    public string ContentType { get; set; } = default!;
    public long FileSize { get; set; }
    public string PublicUrl { get; set; } = default!;
    public string StorageProvider { get; set; } = default!;
    public DateTime CreatedDate { get; set; }
}
