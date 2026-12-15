using HelpDesk.Infrastructure.Services.Jwt;

namespace HelpDesk.Features.Auth.RefreshToken;

public sealed record RefreshTokenResponse(TokenResult Token);
