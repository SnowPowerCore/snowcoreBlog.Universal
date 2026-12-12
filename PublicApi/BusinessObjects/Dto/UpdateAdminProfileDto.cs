namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Full-replace payload of the admin profile update
/// (<c>PUT /api/admins/me/profile/v1</c>). Email is not editable here.
/// </summary>
public record UpdateAdminProfileDto
{
    public string NickName { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string Bio { get; init; } = string.Empty;

    public string PhoneNumber { get; init; } = string.Empty;

    /// <summary>Documents-service document id of the new avatar; <see cref="Guid.Empty"/> removes the avatar.</summary>
    public Guid AvatarDocumentId { get; init; }
}
