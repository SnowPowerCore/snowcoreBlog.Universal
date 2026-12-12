namespace snowcoreBlog.PublicApi.BusinessObjects.Dto;

public sealed record SetReaderNtfyTopicDto
{
    public required string Topic { get; init; }
}