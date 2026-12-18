using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.Department.Set;

public sealed class SetTicketDepartmentHandler
    : ICommandHandler<SetTicketDepartmentCommand, SetTicketDepartmentResponse>
{
    public Task<SetTicketDepartmentResponse> HandleAsync(
        SetTicketDepartmentCommand command,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
