using FluentValidation;

namespace HelpDesk.Features.Auth.ChangePassword.Customer;

public sealed class CustomerChangePasswordValidator : AbstractValidator<CustomerChangePasswordCommand>
{
    public CustomerChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEqual(x => x.CurrentPassword)
            .WithMessage("New password must be different from your current password.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword)
            .WithMessage("The new password and confirmation password do not match.");
    }
}
