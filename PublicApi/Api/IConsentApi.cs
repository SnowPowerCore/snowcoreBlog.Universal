using Apizr.Configuring.Request;
using Refit;
using snowcoreBlog.PublicApi.BusinessObjects.Dto;
using snowcoreBlog.PublicApi.Utilities.Api;

namespace snowcoreBlog.PublicApi.Api;

/// <summary>
/// ConsentManagement endpoints consumed by clients (cookie consent banner).
/// Hand-written companion to the Refitter-generated API interfaces — keep the
/// PublicApi copies (Backend / Frontend / Console) in sync.
/// </summary>
public interface IConsentApi
{
    /// <summary>
    /// Creates the consent record on the first decision or updates the
    /// categories of the record identified by the consent cookie. Issues the
    /// consent cookie on success.
    /// </summary>
    [Headers("Accept: application/json, application/problem+json", "Content-Type: application/json")]
    [Post("/v1")]
    Task<IApiResponse<ApiResponse>> SaveCookieConsent([Body, AliasAs("SaveCookieConsentDto")] SaveCookieConsentDto saveCookieConsentDto, [RequestOptions] IApizrRequestOptions options);

    /// <summary>
    /// Returns the current consent decision for the visitor's consent cookie;
    /// responds 404 when no decision exists yet.
    /// </summary>
    [Headers("Accept: application/json, application/problem+json")]
    [Get("/current/v1")]
    Task<IApiResponse<ApiResponse>> GetCurrentCookieConsent([RequestOptions] IApizrRequestOptions options);
}