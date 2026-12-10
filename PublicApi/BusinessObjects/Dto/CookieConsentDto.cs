namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Persisted consent record for an anonymous visitor. The ConsentId is a
/// random, pseudonymous identifier created at the moment of the FIRST user
/// decision — it exists to prove and update the consent choice, never to
/// track or profile.
/// </summary>
public record CookieConsentDto
{
    public Guid ConsentId { get; init; }

    public CookieConsentCategoriesDto Categories { get; init; } = new();

    /// <summary>Version of the cookie policy this decision was made against.</summary>
    public int PolicyVersion { get; init; }

    public DateTimeOffset CreatedAtUtc { get; init; }

    public DateTimeOffset UpdatedAtUtc { get; init; }
}