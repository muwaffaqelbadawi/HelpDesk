using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Features.Auth.AuthenticatedUser.Get;

public sealed record GetAuthenticatedUserResponse(AuthUserData AuthUserData);
