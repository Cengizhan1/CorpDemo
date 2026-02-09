using NetStarter.Application.DTOs.File;

namespace NetStarter.Application.DTOs.Project;

public class ProjectImageDto
{
    public Guid Id { get; set; }
    public Guid FileEntityId { get; set; }
    public int DisplayOrder { get; set; }
    public FileEntityDto? FileEntity { get; set; }
}
