using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Users.FullArName.Get;

public sealed record GetFullArNameResponse(
    UserInformationData DisplayName);
