namespace HelpDesk.Features.Settings.Admin.Users.Status.Set;

public sealed record SetUserStatusCommand(
    Guid UserId,
    Guid StatusId);
