namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// One version of a legal document. Content bytes live in the Documents service
/// (<see cref="DocumentId"/>); the LegalDocuments service owns the versioning
/// metadata. Expiration is dynamic: a version expires exactly when its successor
/// becomes effective (<see cref="SupersededAt"/>, set atomically at publish time
/// of the successor — a version can never expire without one).
/// </summary>
public class LegalDocumentVersionDto
{
    public Guid Id { get; set; }

    /// <summary>Slug of the legal document type this version belongs to.</summary>
    public string TypeSlug { get; set; } = string.Empty;

    /// <summary>1-based number of this version within its type (publish order).</summary>
    public int VersionNumber { get; set; }

    /// <summary>Title shown in the UI (e.g. "Terms of Service — December 2026").</summary>
    public string DisplayTitle { get; set; } = string.Empty;

    /// <summary>Short human summary of what changed in this version.</summary>
    public string ChangeSummary { get; set; } = string.Empty;

    /// <summary>Id of the underlying document record in the Documents service.</summary>
    public Guid DocumentId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    /// <summary>Absolute URL to download the content (Documents service).</summary>
    public string DownloadUrl { get; set; } = string.Empty;

    /// <summary>Never-expiring short URL of the download (UrlShortener service). Empty when not shortened.</summary>
    public string ShortUrl { get; set; } = string.Empty;

    /// <summary>When this version enters into force.</summary>
    public DateTimeOffset EffectiveFrom { get; set; }

    /// <summary>
    /// When this version left into force because its successor became effective.
    /// Null while it is the newest version of its type (never expires without one).
    /// </summary>
    public DateTimeOffset? SupersededAt { get; set; }

    /// <summary>When the document was explicitly withdrawn without a successor (null while not repealed).</summary>
    public DateTimeOffset? RepealedAt { get; set; }

    public DateTimeOffset PublishedAt { get; set; }

    /// <summary>Whether this version is currently in force at the time of the response.</summary>
    public bool IsInForce { get; set; }
}
