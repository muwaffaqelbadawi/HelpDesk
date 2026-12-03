using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Settings.Users.FullEnName.Get;

public sealed record GetFullEnNameResponse(
    UserInformationData UserInformation);
