namespace NetStarter.Domain.Entities;

public class GalleryTag
{
    public Guid GalleryId { get; set; }
    public Guid TagId { get; set; }

    public Gallery Gallery { get; set; } = default!;
    public Tag Tag { get; set; } = default!;
}
