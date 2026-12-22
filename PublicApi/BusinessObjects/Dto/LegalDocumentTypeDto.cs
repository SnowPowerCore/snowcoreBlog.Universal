namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// One kind of legal document hosted by the LegalDocuments service
/// (e.g. terms-of-service, privacy-policy, cookie-policy).
/// </summary>
public class LegalDocumentTypeDto
{
    /// <summary>Stable identifier used in URLs and lookups (e.g. <c>terms-of-service</c>).</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Human-readable name shown in the UI (e.g. "Terms of Service").</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Short description of what the document covers.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Whether subscribers of this type receive a notification email when a new
    /// version is published (batched by the LegalDocuments service).
    /// </summary>
    public bool NotifyOnPublish { get; set; }
}
