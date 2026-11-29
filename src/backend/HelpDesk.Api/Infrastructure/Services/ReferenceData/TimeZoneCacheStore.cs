using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Caching.Hybrid;

namespace HelpDesk.Infrastructure.Services.ReferenceData;

public sealed class TimeZoneCacheStore(
    HybridCache cache,
    IUserReader userReader)
        : ITimeZoneCacheStore
{
    private const string KeyPrefix = "helpdesk:reference-data:";
    private const string TimeZoneCacheKey = $"{KeyPrefix}timeZone:v1";

    private readonly HybridCache _cache = cache;

    public async Task<IReadOnlyCollection<SeedData>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        return await _cache.GetOrCreateAsync(
            TimeZoneCacheKey,
            async cancel => await GetTimeZoneFromDatabaseAsync(cancel),
            cancellationToken: cancellationToken);
    }

    private async Task<IReadOnlyCollection<SeedData>> GetTimeZoneFromDatabaseAsync(
        CancellationToken cancellationToken)
    {
        return await userReader.GetAllActiveTimeZonesAsync(
            cancellationToken);
    }
}
