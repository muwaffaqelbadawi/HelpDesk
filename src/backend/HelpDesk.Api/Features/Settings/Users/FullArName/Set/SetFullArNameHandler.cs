using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullArName.Set;

public sealed class SetFullArNameHandler
    : ICommandHandler<SetFullArNameCommand, SetFullArNameResponse>
{
    public Task<SetFullArNameResponse> HandleAsync(
        SetFullArNameCommand command,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
