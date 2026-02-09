using NetStarter.Domain.Enums;

namespace NetStarter.Application.DTOs.Tag;

public class TagDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public ModuleType ModuleType { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public List<TagTranslationDto>? Translations { get; set; }
}
