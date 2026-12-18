using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.Priorities.GetAll;

public sealed class GetAllTicketPrioritiesHandler
    : IQueryHandler<GetAllTicketPrioritiesResponse>
{
    public Task<GetAllTicketPrioritiesResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
