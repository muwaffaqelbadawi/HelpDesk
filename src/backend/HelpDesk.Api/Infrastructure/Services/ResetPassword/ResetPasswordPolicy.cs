using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Services.ResetPassword;

public sealed class ResetPasswordPolicy(
    IResetPasswordState state)
        : IResetPasswordPolicy
{
    public async Task EnsurePasswordResetNotRequiredAsync(
        CancellationToken cancellationToken)
    {
        if (await state.MustResetPasswordAsync(cancellationToken))
        {
            throw new PasswordResetRequiredException();
        }
    }
}
