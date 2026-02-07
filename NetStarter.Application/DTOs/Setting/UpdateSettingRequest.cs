namespace NetStarter.Application.DTOs.Setting;

public class UpdateSettingRequest
{
    public string Value { get; set; } = default!;
    public string Group { get; set; } = default!;
    public string? Description { get; set; }
    public List<SettingTranslationDto>? Translations { get; set; }
}
