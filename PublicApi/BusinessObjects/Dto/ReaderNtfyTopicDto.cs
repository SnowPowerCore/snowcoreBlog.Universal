namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

public sealed record ReaderNtfyTopicDto
{
    public string Topic { get; init; } = string.Empty;
}