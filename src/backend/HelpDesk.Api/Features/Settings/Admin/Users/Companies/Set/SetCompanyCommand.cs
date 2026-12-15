namespace HelpDesk.Features.Settings.Admin.Users.Companies.Set;

public sealed record SetCompanyCommand(
    Guid UserId,
    Guid CompanyId);
