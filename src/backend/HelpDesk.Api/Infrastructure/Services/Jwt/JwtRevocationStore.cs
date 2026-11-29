using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace HelpDesk.Infrastructure.Services.Jwt;

public sealed class JwtRevocationStore(
    IDistributedCache cache,
    IDateTimeService dateTimeService)
        : IJwtRevocationStore
{
    private const string KeyPrefix = "helpdesk:security:revoked-jwt:";

    public async Task<bool> IsRevokedAsync(
        Guid jti,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(jti.ToString());

        var value = await cache.GetAsync(
            GetKey(jti),
            cancellationToken);

        return value is not null;
    }

    public async Task RevokeAsync(
        Guid jti,
        DateTimeOffset expiresAt,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(jti.ToString());

        var remainingLifetime = expiresAt - dateTimeService.UtcNow;

        // An expired JWT does not need a revocation entry.
        if (remainingLifetime <= TimeSpan.Zero)
        {
            return;
        }

        await cache.SetAsync(
            GetKey(jti),
            [1],
            new DistributedCacheEntryOptions
            {
                AbsoluteExpiration = expiresAt
            },
            cancellationToken);
    }

    private static string GetKey(Guid jti) =>
        $"{KeyPrefix}{jti}";
}
