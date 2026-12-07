using HelpDesk.Infrastructure.Services.Jwt;

namespace HelpDesk.Features.Auth.Login;

public sealed record LoginResponse(TokenResult Token);
