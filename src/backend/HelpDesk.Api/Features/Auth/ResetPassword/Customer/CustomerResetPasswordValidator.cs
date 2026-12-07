using FluentValidation;

namespace HelpDesk.Features.Auth.ResetPassword.Customer;

public sealed class CustomerResetPasswordValidator
    : AbstractValidator<CustomerResetPasswordCommand>
{
    public CustomerResetPasswordValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty();
    }
}
