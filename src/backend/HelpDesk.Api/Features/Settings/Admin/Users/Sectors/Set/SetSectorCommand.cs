namespace HelpDesk.Features.Settings.Admin.Users.Sectors.Set;

public sealed record SetSectorCommand(
    Guid UserId,
    Guid SectorId);