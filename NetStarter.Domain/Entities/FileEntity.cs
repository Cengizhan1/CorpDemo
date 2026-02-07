using NetStarter.Domain.Common;

namespace NetStarter.Domain.Entities;

public class FileEntity : BaseEntity
{
    public string FileName { get; set; } = default!;
    public string StoredFileName { get; set; } = default!;
    public string FilePath { get; set; } = default!;
    public string ContentType { get; set; } = default!;
    public long FileSize { get; set; }
    public string PublicUrl { get; set; } = default!;
    public string StorageProvider { get; set; } = default!;
}
