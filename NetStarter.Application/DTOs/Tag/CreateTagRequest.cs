using NetStarter.Domain.Enums;

namespace NetStarter.Application.DTOs.Tag;

public class CreateTagRequest
{
    public string Name { get; set; } = default!;
    public string? Slug { get; set; }
    public ModuleType ModuleType { get; set; }
    public List<TagTranslationDto>? Translations { get; set; }
}
