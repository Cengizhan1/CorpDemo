using System.Globalization;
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

            var languages = header.Split(',')
                .Select(part =>
                {
                    var segments = part.Trim().Split(';');
                    var lang = segments[0].Trim();
                    var quality = 1.0;

                    if (segments.Length > 1)
                    {
                        var qPart = segments[1].Trim();
                        if (qPart.StartsWith("q=", StringComparison.OrdinalIgnoreCase))
                            double.TryParse(qPart[2..], NumberStyles.Float, CultureInfo.InvariantCulture, out quality);
                    }

                    return (Language: lang, Quality: quality);
                })
                .OrderByDescending(x => x.Quality)
                .FirstOrDefault();

            return string.IsNullOrEmpty(languages.Language) ? null : languages.Language;
        }
    }

    public bool IsAdminRequest
    {
        get
        {
            var path = _httpContextAccessor.HttpContext?.Request.Path.Value;
            return path?.StartsWith("/admin/", StringComparison.OrdinalIgnoreCase) == true;
        }
    }
}
