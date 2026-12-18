using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Admin.Tickets.Status.GetAll;

public sealed record GetAllTicketStatusesQuery(
    IReadOnlyCollection<SeedData> Statuses);
