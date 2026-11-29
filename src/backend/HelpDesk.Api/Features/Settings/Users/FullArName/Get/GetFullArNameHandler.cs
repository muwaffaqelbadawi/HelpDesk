using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullArName.Get;

public sealed class GetFullArNameHandler
    : ICommandHandler<GetFullArNameResponse>
{
    public Task HandleAsync(
        GetFullArNameResponse command,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
