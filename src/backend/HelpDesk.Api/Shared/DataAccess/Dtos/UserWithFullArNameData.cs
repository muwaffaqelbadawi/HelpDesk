using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;

namespace HelpDesk.Shared.DataAccess.Dtos;

public sealed class UserWithFullArNameData
{
    public required ApplicationUser User { get; init; }
    public string? FullArName { get; init; }
}
