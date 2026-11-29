namespace HelpDesk.Features.Users.UpdateMy;

public sealed record UpdateMyAccountResponse(
    byte[] UserRowVersion,
    byte[] EmployeeRowVersion);
