namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>Outcome of a revocation operation: how many live tokens were revoked.</summary>
public sealed record RevokeManagedTokensResultDto
{
    public required int RevokedCount { get; init; }
}
