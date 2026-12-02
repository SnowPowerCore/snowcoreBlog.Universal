namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>Request to revoke every live access token of one user (kind-scoped).</summary>
public sealed record RevokeManagedUserTokensRequestDto
{
    /// <summary>"reader" or "admin".</summary>
    public required string Kind { get; init; }

    public required Guid UserId { get; init; }
}
