using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Users.Availability.Create;

public sealed record CreateEmployeeAvailabilityResponse(
    IReadOnlyCollection<EmployeeAvailabilityData> Availabilities);
