namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Admin profile as returned by the admin self-service endpoints
/// (<c>GET /api/admins/me/profile/v1</c>). Email is shown read-only — admin
/// emails change through the invite flow only.
/// </summary>
public record AdminProfileDto
{
    public required Guid Id { get; init; }

    public required string Email { get; init; }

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
