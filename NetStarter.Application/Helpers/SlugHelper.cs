using System.Text;
using System.Text.RegularExpressions;

namespace NetStarter.Application.Helpers;

public static partial class SlugHelper
{
    private static readonly Dictionary<char, string> TurkishCharMap = new()
    {
        ['ş'] = "s",
        ['Ş'] = "s",
        ['ç'] = "c",
        ['Ç'] = "c",
        ['ğ'] = "g",
        ['Ğ'] = "g",
        ['ı'] = "i",
        ['İ'] = "i",
        ['ö'] = "o",
        ['Ö'] = "o",
        ['ü'] = "u",
        ['Ü'] = "u"
    };

    public static string GenerateSlug(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var sb = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (TurkishCharMap.TryGetValue(c, out var replacement))
                sb.Append(replacement);
            else
                sb.Append(c);
        }

        var slug = sb.ToString().ToLowerInvariant();

        slug = NonAlphanumericRegex().Replace(slug, "");
        slug = WhitespaceRegex().Replace(slug, "-");
        slug = MultipleDashRegex().Replace(slug, "-");
        slug = slug.Trim('-');

        if (slug.Length > 200)
        {
            slug = slug[..200];
            var lastDash = slug.LastIndexOf('-');
            if (lastDash > 0)
                slug = slug[..lastDash];
        }

        return slug;
    }

    [GeneratedRegex("[^a-z0-9\\s-]")]
    private static partial Regex NonAlphanumericRegex();

    [GeneratedRegex("\\s+")]
    private static partial Regex WhitespaceRegex();

    [GeneratedRegex("-{2,}")]
    private static partial Regex MultipleDashRegex();
}
