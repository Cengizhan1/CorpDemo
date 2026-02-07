namespace NetStarter.Domain.Common;

public abstract class BaseTranslation
{
    public Guid Id { get; set; }
    public Guid EntityId { get; set; }
    public string LanguageCode { get; set; } = default!;
}
