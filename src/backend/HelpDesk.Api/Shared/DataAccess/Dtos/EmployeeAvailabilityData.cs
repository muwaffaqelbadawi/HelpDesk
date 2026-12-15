using HelpDesk.Infrastructure.Database.Data.Business.Entities;

namespace HelpDesk.Shared.DataAccess.Dtos;

public sealed class EmployeeAvailabilityData
{
    public AvailabilityStatus? Status { get; init; }

    public AvailabilityReason? Reason { get; init; }

    public DateTimeOffset? StartsAt { get; init; }

    public DateTimeOffset? EndsAt { get; init; }

    public string? Message { get; init; }
}
