using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Shared.Interfaces;

public interface ILanguageCacheStore
{
    Task<IReadOnlyCollection<SeedData>> GetAsync(
       CancellationToken cancellationToken = default);
}
