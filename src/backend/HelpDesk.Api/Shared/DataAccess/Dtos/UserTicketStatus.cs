using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;

namespace HelpDesk.Shared.DataAccess.Dtos;

public sealed class UserTicketStatus
{
    public required ApplicationUser User { get; init; }
    public string? StatusName { get; init; }
}
