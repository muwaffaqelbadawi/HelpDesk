using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Users.GetMy;

public sealed record GetMyAccountResponse(
    UserAccountData UserAccountData);