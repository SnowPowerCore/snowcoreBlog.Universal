namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Full-replace payload of the reader profile update
/// (<c>PUT /api/readers/profile/v1</c> and <c>PUT /api/readers/admin/accounts/&#123;id&#125;/profile/v1</c>).
/// Every field is sent as it should read after the update.
/// </summary>
public record UpdateReaderProfileDto
{
    public string NickName { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string Bio { get; init; } = string.Empty;

    public string PhoneNumber { get; init; } = string.Empty;

    /// <summary>Documents-service document id of the new avatar; <see cref="Guid.Empty"/> removes the avatar.</summary>
    public Guid AvatarDocumentId { get; init; }
}
