using FluentValidation;

namespace HelpDesk.Features.Auth.ResetPassword.Admin;

public sealed class AdminResetPasswordValidator
    : AbstractValidator<AdminResetPasswordCommand>
{
    public AdminResetPasswordValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty();
    }
}
