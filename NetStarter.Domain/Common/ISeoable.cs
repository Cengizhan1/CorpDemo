namespace NetStarter.Domain.Common;

public interface ISeoable
{
    string Slug { get; set; }
    string? MetaTitle { get; set; }
    string? MetaDescription { get; set; }
}
