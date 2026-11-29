using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Caching.Hybrid;

namespace HelpDesk.Infrastructure.Services.ReferenceData;

public sealed class LanguageCacheStore(
    HybridCache cache,
    IUserReader userReader)
        : ILanguageCacheStore
{
    private const string KeyPrefix = "helpdesk:reference-data:";
    private const string LanguagesCacheKey = $"{KeyPrefix}languages:v1";

    private readonly HybridCache _cache = cache;

    public async Task<IReadOnlyCollection<SeedData>> GetAsync(
        CancellationToken cancellationToken = default)
    {
        return await _cache.GetOrCreateAsync(
            LanguagesCacheKey,
            async cancel => await GetLanguagesFromDatabaseAsync(cancel),
            cancellationToken: cancellationToken);
    }

    private async Task<IReadOnlyCollection<SeedData>> GetLanguagesFromDatabaseAsync(
        CancellationToken cancellationToken)
    {
        return await userReader.GetAllActiveLanguagesAsync(
            cancellationToken);
    }
}
