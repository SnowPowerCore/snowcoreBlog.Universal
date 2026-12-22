using Apizr.Configuring.Request;
using Refit;
using snowcoreBlog.PublicApi.Utilities.Api;

namespace snowcoreBlog.PublicApi.Api;

/// <summary>
/// LegalDocuments endpoints consumed by clients (latest in-force legal documents
/// and their version history). Hand-written companion to the Refitter-generated
/// API interfaces — keep the PublicApi copies (Backend / Frontend / Console) in
/// sync; see <c>.refitter-legaldocuments</c> for the regeneration config.
/// </summary>
public interface ILegalDocumentsApi
{
    /// <summary>Lists every hosted legal document type.</summary>
    [Headers("Accept: application/json, application/problem+json")]
    [Get("/types/v1")]
    Task<IApiResponse<ApiResponse>> GetLegalDocumentTypes([RequestOptions] IApizrRequestOptions options);

    /// <summary>Returns the version of a type that is currently in force (effective and not superseded).</summary>
    [Headers("Accept: application/json, application/problem+json")]
    [Get("/types/{slug}/current/v1")]
    Task<IApiResponse<ApiResponse>> GetCurrentLegalDocumentVersion(string slug, [RequestOptions] IApizrRequestOptions options);

    /// <summary>Full version history of a type, newest effective date first (includes superseded and scheduled versions).</summary>
    [Headers("Accept: application/json, application/problem+json")]
    [Get("/types/{slug}/versions/v1")]
    Task<IApiResponse<ApiResponse>> GetLegalDocumentVersionHistory(string slug, [RequestOptions] IApizrRequestOptions options);

    /// <summary>One version of a type by its 1-based version number (view previous versions).</summary>
    [Headers("Accept: application/json, application/problem+json")]
    [Get("/types/{slug}/versions/{versionNumber}/v1")]
    Task<IApiResponse<ApiResponse>> GetLegalDocumentVersion(string slug, int versionNumber, [RequestOptions] IApizrRequestOptions options);

    [Headers("Accept: application/json, application/problem+json")]
    [Get("/ping/v1")]
    Task<IApiResponse<string>> Ping([RequestOptions] IApizrRequestOptions options);
}
