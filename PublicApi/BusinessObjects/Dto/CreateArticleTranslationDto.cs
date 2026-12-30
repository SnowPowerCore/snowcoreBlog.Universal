namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

// Additional language version submitted together with the article's primary (original) version at creation.
public record CreateArticleTranslationDto
{
    public required string LanguageCode { get; init; }

    // Title in this language; the article keeps the primary version's title for slug/search.
    public required string Title { get; init; }

    public required string Markdown { get; init; }

    // Short summary shown in lists; null = derive from content on the client.
    public string? Excerpt { get; init; }

    // SEO meta description; null = fall back to Excerpt.
    public string? MetaDescription { get; init; }
}