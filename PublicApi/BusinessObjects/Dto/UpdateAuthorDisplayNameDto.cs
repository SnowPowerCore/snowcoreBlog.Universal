namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Payload of the author display-name update
/// (<c>PUT /api/authors/author/profile/v1</c> and
/// <c>PUT /api/authors/admin/accounts/&#123;id&#125;/profile/v1</c>).
/// </summary>
public record UpdateAuthorDisplayNameDto
{
    public string DisplayName { get; init; } = string.Empty;
}
