using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Users.Availability.Get;

public sealed record class GetEmployeeAvailabilityResponse(
    IReadOnlyCollection<EmployeeAvailabilityData> Data);
