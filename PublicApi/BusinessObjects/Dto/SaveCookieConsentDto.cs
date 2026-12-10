namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Creates the consent record on the first decision (no consent cookie yet)
/// or replaces the categories of the record identified by the consent cookie.
/// </summary>
public record SaveCookieConsentDto
{
    public CookieConsentCategoriesDto Categories { get; init; } = new();

    /// <summary>Must equal <see cref="CookieConsentConstants.CurrentPolicyVersion"/>.</summary>
    public int PolicyVersion { get; init; }
}