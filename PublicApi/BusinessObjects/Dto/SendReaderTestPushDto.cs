namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

public sealed record SendReaderTestPushDto
{
    /// <summary>Topic override; when empty the reader's stored topic is used.</summary>
    public string Topic { get; init; } = string.Empty;

    public string Subject { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;
}