using Apizr.Configuring.Request;
using Refit;
using snowcoreBlog.PublicApi.Utilities.Api;

namespace snowcoreBlog.PublicApi.Api;

/// <summary>
/// Documents endpoints consumed by clients (article editor image uploads and
/// dedup lookups). Hand-written companion to the Refitter-generated API
/// interfaces — keep the PublicApi copies (Backend / Frontend / Console) in sync.
/// </summary>
public interface IDocumentsApi
{
    /// <summary>Returns the stored document for a hex-encoded SHA-256 checksum (dedup lookup).</summary>
    [Headers("Accept: application/json, application/problem+json")]
    [Get("/by-checksum/{checksum}/v1")]
    Task<IApiResponse<ApiResponse>> GetDocumentByChecksum(string checksum, [RequestOptions] IApizrRequestOptions options);

    /// <summary>Uploads a document (multipart form-data). Dedup-aware: identical content returns the existing record.</summary>
    [Headers("Accept: application/json, application/problem+json")]
    [Post("/upload/v1")]
    Task<IApiResponse<ApiResponse>> UploadDocument([AliasAs("file")] StreamPart file, [AliasAs("category")] string category, [RequestOptions] IApizrRequestOptions options);
}
