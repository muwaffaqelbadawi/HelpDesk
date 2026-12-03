using FluentValidation;

namespace HelpDesk.Features.Settings.Users.FullArName.Set;

public class SetFullArNameValidator
    : AbstractValidator<SetFullArNameCommand>
{
    public SetFullArNameValidator()
    {
        RuleFor(x => x.FullArName)
            .NotEmpty()
            .MaximumLength(200);
    }
}
