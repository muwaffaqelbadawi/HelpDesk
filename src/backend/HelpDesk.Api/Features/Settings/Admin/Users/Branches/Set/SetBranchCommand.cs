namespace HelpDesk.Features.Settings.Admin.Users.Branches.Set;

public sealed record SetBranchCommand(
    Guid UserId,
    Guid BranchId);
