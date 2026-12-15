using HelpDesk.Infrastructure.Database.Data.Business.Entities;

namespace HelpDesk.Features.Users.Availability.Create;

public sealed record CreateEmployeeAvailabilityCommand(
    AvailabilityStatus Status,
    AvailabilityReason Reason,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    string? Message);
