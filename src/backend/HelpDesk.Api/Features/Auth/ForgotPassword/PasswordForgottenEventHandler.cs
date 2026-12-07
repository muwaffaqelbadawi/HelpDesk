using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.ForgotPassword;

public sealed class PasswordForgottenEventHandler
        : IDomainEventHandler<PasswordForgottenEvent>
{
    public Task HandleAsync(
        PasswordForgottenEvent @event,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
