namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Reader profile as returned by the profile endpoints. The reader's own
/// surface (<c>GET /api/readers/profile/v1</c>) and the admin portal surface
/// (<c>GET /api/readers/admin/accounts/&#123;id&#125;/profile/v1</c>) both return it.
/// </summary>
public record ReaderProfileDto
{
    public required Guid Id { get; init; }

    public required Guid UserId { get; init; }

    public string NickName { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string Bio { get; init; } = string.Empty;

    public string PhoneNumber { get; init; } = string.Empty;

    /// <summary>Documents-service document id of the avatar; <see cref="Guid.Empty"/> when unset.</summary>
    public Guid AvatarDocumentId { get; init; }

    /// <summary>UTC timestamp of the last nickname change; null when the nickname was never changed.</summary>
    public DateTime? NickNameChangedAtUtc { get; init; }
}
