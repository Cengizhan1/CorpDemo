namespace NetStarter.Domain.Entities;

public class GalleryImage
{
    public Guid Id { get; set; }
    public Guid GalleryId { get; set; }
    public Guid FileEntityId { get; set; }
    public int DisplayOrder { get; set; }

    public Gallery Gallery { get; set; } = default!;
    public FileEntity FileEntity { get; set; } = default!;
}
