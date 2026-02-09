namespace NetStarter.Domain.Entities;

public class ProjectTag
{
    public Guid ProjectId { get; set; }
    public Guid TagId { get; set; }

    public Project Project { get; set; } = default!;
    public Tag Tag { get; set; } = default!;
}
