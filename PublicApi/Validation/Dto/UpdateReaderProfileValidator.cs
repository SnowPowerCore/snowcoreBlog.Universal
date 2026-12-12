using FluentValidation;
using snowcoreBlog.PublicApi.BusinessObjects.Dto;

namespace snowcoreBlog.PublicApi.Validation.Dto;

public sealed class UpdateReaderProfileValidator : AbstractValidator<UpdateReaderProfileDto>
{
    public UpdateReaderProfileValidator()
    {
        RuleFor(x => x.NickName).NotEmpty().Length(3, 30);
        RuleFor(x => x.FirstName).Length(0, 100);
        RuleFor(x => x.LastName).Length(0, 100);
        RuleFor(x => x.Bio).Length(0, 1000);
        // Optional phone: empty is fine; otherwise a loose international form
        // (optional leading +, digits with separators), 3-24 characters.
        RuleFor(x => x.PhoneNumber).Matches(@"^(\+?[0-9()\-\s]{3,24})?$");
    }
}
