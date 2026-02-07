namespace NetStarter.Application.Interfaces;

public interface ILanguageContext
{
    string? CurrentLanguage { get; }
    bool IsAdminRequest { get; }
}
