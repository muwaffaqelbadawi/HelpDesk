using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullEnName.Set;

public sealed class SetFullEnNameHandler
    : ICommandHandler<SetFullEnNameCommand, SetFullEnNameResponse>
{
    public Task<SetFullEnNameResponse> HandleAsync(
        SetFullEnNameCommand command,
        CancellationToken cancellationToken)
    {


        throw new NotImplementedException();
    }
}
