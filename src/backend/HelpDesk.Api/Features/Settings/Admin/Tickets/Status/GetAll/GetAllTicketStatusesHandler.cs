using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Tickets.Status.GetAll;

public sealed class GetAllTicketStatusesHandler
    : IQueryHandler<GetAllTicketStatusesQuery, GetAllTicketStatusesResponse>
{
    public Task<GetAllTicketStatusesResponse> HandleAsync(
        GetAllTicketStatusesQuery query,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
