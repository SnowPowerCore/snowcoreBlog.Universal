namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Author profile as returned by the author profile endpoints
/// (<c>GET /api/authors/author/profile/v1</c> and
/// <c>GET /api/authors/admin/accounts/&#123;id&#125;/profile/v1</c>).
/// </summary>
public record AuthorProfileDto
{
    public required Guid Id { get; init; }

    public required Guid UserId { get; init; }

    public string DisplayName { get; init; } = string.Empty;

    /// <summary>UTC timestamp of the last display-name change; null when it was never changed.</summary>
    public DateTime? DisplayNameChangedAtUtc { get; init; }
}
