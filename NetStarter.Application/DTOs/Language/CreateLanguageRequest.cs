namespace NetStarter.Application.DTOs.Language;

public class CreateLanguageRequest
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}
