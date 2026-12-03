using FluentValidation;

namespace HelpDesk.Features.Settings.Users.FullEnName.Set;

public sealed class SetFullEnNameValidator
    : AbstractValidator<SetFullEnNameCommand>
{
    public SetFullEnNameValidator()
    {
        RuleFor(x => x.FullEnName)
            .NotEmpty()
            .MaximumLength(200);
    }
}
