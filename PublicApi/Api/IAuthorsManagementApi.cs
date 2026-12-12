using Refit;
using Apizr.Configuring.Request;
using snowcoreBlog.PublicApi.BusinessObjects.Dto;
using snowcoreBlog.PublicApi.Utilities.Api;

#nullable enable annotations

namespace snowcoreBlog.PublicApi.Api;

/// <summary>
/// API interface for Authors Management operations.
/// </summary>
[Headers("Accept: application/json, application/problem+json")]
public partial interface IAuthorsManagementApi
{
    /// <summary>
    /// Become an author by converting a reader account to an author account.
    /// </summary>
    /// <param name="request">The become author request containing user ID and display name.</param>
    /// <param name="requestVerificationToken">A required antiforgery token that has to be sent along the request with implicit cookie as a pair.</param>
    /// <param name="options">The Apizr request options.</param>
    /// <returns>API response containing the result of the operation.</returns>
    [Headers("Content-Type: application/json")]
    [Post("/author/become/v1")]
    Task<IApiResponse<ApiResponse>> BecomeAuthor(
        [Body] BecomeAuthorAccountRequestDto request,
        [Header("RequestVerificationToken")] string requestVerificationToken,
        [RequestOptions] IApizrRequestOptions options);

    /// <summary>Returns the author profile of the caller (reader JWT; authors share the reader identity).</summary>
    /// <param name="options">The Apizr request options.</param>
    /// <returns>API response containing the author profile.</returns>
    [Headers("Accept: application/json, application/problem+json")]
    [Get("/author/profile/v1")]
    Task<IApiResponse<ApiResponse>> GetAuthorProfile([RequestOptions] IApizrRequestOptions options);

    /// <summary>Updates the own author display name (one change per rolling month).</summary>
    /// <param name="request">The display-name update payload.</param>
    /// <param name="requestVerificationToken">A required antiforgery token that has to be sent along the request with implicit cookie as a pair.</param>
    /// <param name="options">The Apizr request options.</param>
    /// <returns>API response containing the updated author profile.</returns>
    [Headers("Content-Type: application/json")]
    [Put("/author/profile/v1")]
    Task<IApiResponse<ApiResponse>> UpdateAuthorDisplayName(
        [Body] UpdateAuthorDisplayNameDto request,
        [Header("RequestVerificationToken")] string requestVerificationToken,
        [RequestOptions] IApizrRequestOptions options);
}
