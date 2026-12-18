using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Users.TimeZones.GetAll;

public sealed record GetAllTimeZonesResponse(
    IReadOnlyCollection<SeedData> TimeZones);
