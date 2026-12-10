namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// User choice per optional cookie category. Strictly necessary cookies are
/// not modeled — they are always enabled and cannot be turned off.
/// </summary>
public record CookieConsentCategoriesDto
{
    /// <summary>Preference/functionality cookies (theme, layout, saved view settings).</summary>
    public bool Functional { get; init; }

    /// <summary>Analytics/measurements cookies (aggregated, privacy-friendly usage statistics).</summary>
    public bool Analytics { get; init; }

    /// <summary>Marketing/third-party cookies.</summary>
    public bool Marketing { get; init; }
}