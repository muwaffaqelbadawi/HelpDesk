namespace HelpDesk.Features.Users.UpdateMy;

public sealed record UpdateMyAccountBody(
    string FullEnName,
    string FullArName,
    string UserName,
    string Email,
    byte[] UserRowVersion,
    byte[] EmployeeRowVersion);
