namespace NetStarter.Application.DTOs.Setting;

public class SettingDto
{
    public Guid Id { get; set; }
    public string Key { get; set; } = default!;
    public string Value { get; set; } = default!;
    public string Group { get; set; } = default!;
    public string? Description { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public List<SettingTranslationDto>? Translations { get; set; }
}
