using HelpDesk.Shared.DataAccess.Dtos;

namespace HelpDesk.Shared.Interfaces;

public interface ITimeZoneCacheStore
{
    Task<IReadOnlyCollection<SeedData>> GetAsync(
       CancellationToken cancellationToken = default);
}
