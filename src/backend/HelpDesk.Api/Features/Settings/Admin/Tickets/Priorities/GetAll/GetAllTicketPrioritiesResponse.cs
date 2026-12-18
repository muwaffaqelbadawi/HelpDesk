using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Admin.Tickets.Priorities.GetAll;

public sealed record GetAllTicketPrioritiesResponse(
    IReadOnlyCollection<SeedData> Priorities);
