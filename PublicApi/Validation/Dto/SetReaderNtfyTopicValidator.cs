using FluentValidation;
using snowcoreBlog.PublicApi.BusinessObjects.Dto;

namespace snowcoreBlog.PublicApi.Validation.Dto;

public sealed class SetReaderNtfyTopicValidator : AbstractValidator<SetReaderNtfyTopicDto>
{
    public SetReaderNtfyTopicValidator()
    {
        // ntfy topic charset: letters, digits, underscore and dash, 1-64 characters.
        RuleFor(x => x.Topic).NotEmpty().Matches("^[A-Za-z0-9_-]{1,64}$");
    }
}