namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Opt-in record for "notify me by email when a new version of this legal
/// document type is published". Used both as a subscribe request (Id/SubscribedAt
/// are ignored on input) and as the response payload.
/// </summary>
public class LegalDocumentNotificationSubscriptionDto
{
    public Guid Id { get; set; }

    /// <summary>Recipient email address.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Slug of the legal document type to watch.</summary>
    public string TypeSlug { get; set; } = string.Empty;

    public DateTimeOffset SubscribedAt { get; set; }
}
