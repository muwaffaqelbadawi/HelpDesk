namespace HelpDesk.Shared.Interfaces;

public interface IUserContext
{
    string UserId { get; }

    Guid GuidUserId { get; }

    Guid SessionId { get; }

    Guid JwtId { get; }

    DateTimeOffset? JwtExpiresAt { get; }

    string UserName { get; }

    bool IsAuthenticated { get; }

    bool HasClaims { get; }

    string? UserAgent { get; }

    string? Browser { get; }

    string? IpAddress { get; }

    string TraceId { get; }

    string CorrelationId { get; }
}
