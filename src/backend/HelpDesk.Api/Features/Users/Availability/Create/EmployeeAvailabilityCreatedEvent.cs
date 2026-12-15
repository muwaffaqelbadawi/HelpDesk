using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Availability.Create;

public sealed record EmployeeAvailabilityCreatedEvent(
    IReadOnlyCollection<EmployeeAvailabilityData> PreviousAvailabilities,
    IReadOnlyCollection<EmployeeAvailabilityData> NewAvailabilities,
    DateTimeOffset OccurredAt) : IDomainEvent;

