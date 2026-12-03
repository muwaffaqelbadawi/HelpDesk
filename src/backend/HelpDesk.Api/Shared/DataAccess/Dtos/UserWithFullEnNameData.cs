using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;

namespace HelpDesk.Shared.DataAccess.Dtos;

public sealed class UserWithFullEnNameData
{
    public required ApplicationUser User { get; init; }
    public string? FullEnName { get; init; }
}
