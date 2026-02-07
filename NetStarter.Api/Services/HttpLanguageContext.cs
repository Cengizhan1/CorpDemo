using NetStarter.Application.Interfaces;

namespace NetStarter.Api.Services;

public class HttpLanguageContext : ILanguageContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpLanguageContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? CurrentLanguage
    {
        get
        {
            var header = _httpContextAccessor.HttpContext?.Request.Headers.AcceptLanguage.FirstOrDefault();
            if (string.IsNullOrEmpty(header)) return null;
            return header.Split(',')[0].Split(';')[0].Trim();
        }
    }

    public bool IsAdminRequest
    {
        get
        {
            var path = _httpContextAccessor.HttpContext?.Request.Path.Value;
            return path?.StartsWith("/api/admin/", StringComparison.OrdinalIgnoreCase) == true;
        }
    }
}
