using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Shared.DataAccess.Repositories;

public sealed class UserSessionRepository(AppDbContext dbContext)
    : IUserSessionRepository
{
    public async Task AddAsync(
        ApplicationUserSession userSession,
        CancellationToken cancellationToken)
    {
        dbContext.UserSessions.Add(userSession);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> UpdateAsync(
        ApplicationUserSession session,
        DateTimeOffset now,
        TimeSpan lifetime,
        CancellationToken cancellationToken)
    {
        var candidateExpiration = now.Add(lifetime);

        var strategy = dbContext.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction =
                await dbContext.Database.BeginTransactionAsync(cancellationToken);

            var updatedRows = await dbContext.UserSessions
                .Where(x =>
                    x.Id == session.Id
                    && x.RevokedAt == null
                    && x.ExpiresAt != null
                    && x.ExpiresAt > now)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        x => x.LastActivityAt,
                        x => x.LastActivityAt == null || x.LastActivityAt < now
                            ? now
                            : x.LastActivityAt)
                    .SetProperty(
                        x => x.ExpiresAt,
                        x => x.ExpiresAt > candidateExpiration
                            ? x.ExpiresAt
                            : candidateExpiration),
                    cancellationToken);

            if (updatedRows == 0)
                return 0;

            var expiresAt = await dbContext.UserSessions
                .Where(x => x.Id == session.Id)
                .Select(x => x.ExpiresAt)
                .SingleAsync(cancellationToken);

            if (expiresAt is null)
                return 0;

            await dbContext.RefreshTokens
                .Where(x =>
                    x.UserId == session.UserId
                    && x.UserSessionId == session.Id
                    && x.RevokedAt == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.ExpiresAt, expiresAt),
                    cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return updatedRows;
        });
    }

    public async Task<int> RevokeAsync(
        Guid sessionId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserSessions
            .Where(
                  x => x.Id == sessionId
                    && x.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now),
                    cancellationToken);
    }

    public async Task<int> RevokeAllAsync(
        Guid userId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserSessions
            .Where(x => x.UserId == userId
                && x.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now),
                    cancellationToken);
    }

    // Terminate all other sessions across all devices
    // except the current one
    public async Task<int> RevokeAllOtherAsync(
        Guid userId,
        Guid currentSessionId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserSessions
            .Where(x => x.UserId == userId
                && x.Id != currentSessionId
                && x.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now),
                    cancellationToken);
    }
}
