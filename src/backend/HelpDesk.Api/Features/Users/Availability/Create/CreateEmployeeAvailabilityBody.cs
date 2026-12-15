using HelpDesk.Infrastructure.Database.Data.Business.Entities;

namespace HelpDesk.Features.Users.Availability.Create;

public sealed record CreateEmployeeAvailabilityBody(
    AvailabilityStatus Status,
    AvailabilityReason Reason,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    string? Message);
