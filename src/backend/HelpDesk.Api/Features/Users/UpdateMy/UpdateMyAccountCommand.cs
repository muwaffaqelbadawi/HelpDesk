namespace HelpDesk.Features.Users.UpdateMy;

public sealed record UpdateMyAccountCommand(
    string UserName,
    string Email,
    string FullEnName,
    string FullArName,
    byte[] UserRowVersion,
    byte[] EmployeeRowVersion);
