using FluentValidation;
using snowcoreBlog.PublicApi.BusinessObjects.Dto;

namespace snowcoreBlog.PublicApi.Validation.Dto;

public sealed class UpdateAuthorDisplayNameValidator : AbstractValidator<UpdateAuthorDisplayNameDto>
{
    public UpdateAuthorDisplayNameValidator()
    {
        RuleFor(x => x.DisplayName).NotEmpty().Length(3, 30);
    }
}
