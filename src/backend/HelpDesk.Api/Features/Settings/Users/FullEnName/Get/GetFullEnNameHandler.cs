using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullEnName.Get;

public sealed class GetFullEnNameHandler
    : ICommandHandler<GetFullEnNameResponse>
{
    public Task HandleAsync(
        GetFullEnNameResponse command,
        CancellationToken cancellationToken)
    {



        throw new NotImplementedException();
    }
}
