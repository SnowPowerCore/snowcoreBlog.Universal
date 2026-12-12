namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

/// <summary>
/// Admin review decision for a submitted article. Approving publishes the
/// article immediately; rejecting stores the comment and returns the article
/// to the author for revision.
/// </summary>
public record SetArticleReviewDecisionDto
{
    public required bool Approve { get; init; }

    // Required when Approve is false; shown to the author as the rejection reason.
    public string? Comment { get; init; }
}
