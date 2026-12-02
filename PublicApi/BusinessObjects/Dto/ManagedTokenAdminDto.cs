namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// One live access token as surfaced to the admin portal. Carries no token
/// material — only the random jti identifier and non-secret metadata.
/// </summary>
public sealed record ManagedTokenAdminDto
{
    /// <summary>"reader" or "admin" (authors share reader tokens).</summary>
    public required string Kind { get; init; }

    public required Guid UserId { get; init; }

    public required string TokenId { get; init; }

    public required DateTimeOffset ExpiresAtUtc { get; init; }
}
