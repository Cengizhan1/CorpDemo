namespace NetStarter.Domain.Entities;

public class ProjectImage
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid FileEntityId { get; set; }
    public int DisplayOrder { get; set; }

    public Project Project { get; set; } = default!;
    public FileEntity FileEntity { get; set; } = default!;
}
