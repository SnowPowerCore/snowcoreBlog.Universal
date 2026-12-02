namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>Request to revoke a single access token by its jti identifier.</summary>
public sealed record RevokeManagedTokenRequestDto
{
    public required string TokenId { get; init; }
}
