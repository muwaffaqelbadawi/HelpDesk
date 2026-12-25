using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Shared.DataAccess.Repositories;

public sealed class RefreshTokenRepository(AppDbContext dbContext) : IRefreshTokenRepository
{
    public async Task AddAsync(
        ApplicationRefreshToken refreshToken,
        CancellationToken cancellationToken)
    {
        dbContext.RefreshTokens.Add(refreshToken);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> RevokeAllAsync(
        Guid userId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.RefreshTokens
            .Where(x => x.UserId == userId
                && x.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now),
                    cancellationToken);
    }

    public async Task<int> RevokeAllOtherAsync(
        Guid userId,
        Guid currentSessionId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.RefreshTokens
            .Where(x => x.UserId == userId
                  && x.UserSessionId != currentSessionId
                  && x.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now),
                    cancellationToken);
    }

    public async Task<int> RevokeAsync(
        Guid userId,
        Guid userSessionId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return await dbContext.RefreshTokens
            .Where(x => x.UserId == userId
                && x.UserSessionId == userSessionId
                && x.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now),
                    cancellationToken);
    }

    public async Task<DateTimeOffset?> RotateAsync(
        Guid currentRefreshTokenId,
        ApplicationRefreshToken replacement,
        DateTimeOffset now,
        TimeSpan sessionLifetime,
        CancellationToken cancellationToken)
    {
        if (replacement.Id == Guid.Empty)
            throw new ArgumentException(
                "Replacement ID must be assigned.",
                nameof(replacement));

        if (dbContext.ChangeTracker.HasChanges())
            throw new InvalidOperationException(
                "RotateAsync requires no pending changes.");

        var candidateExpiration = now.Add(sessionLifetime);

        DateTimeOffset? attemptedExpiresAt = null;
        var succeeded = false;

        Task<bool> IsCommittedAsync(CancellationToken ct) =>
            dbContext.RefreshTokens
                .AsNoTracking()
                .AnyAsync(next =>
                    next.Id == replacement.Id
                    && next.UserId == replacement.UserId
                    && next.UserSessionId == replacement.UserSessionId
                    && next.ExpiresAt >= attemptedExpiresAt
                    && dbContext.RefreshTokens.Any(old =>
                        old.Id == currentRefreshTokenId
                        && old.UserId == replacement.UserId
                        && old.UserSessionId == replacement.UserSessionId
                        && old.RevokedAt != null),
                    ct);

        var strategy = dbContext.Database.CreateExecutionStrategy();

        try
        {
            var result = await strategy.ExecuteInTransactionAsync<DateTimeOffset>(
                operation: async ct =>
                {
                    // Clear state left by a previous attempt.
                    dbContext.Entry(replacement).State = EntityState.Detached;

                    // 1. Validate and extend the session.
                    var sessionRows = await dbContext.UserSessions
                        .Where(x =>
                            x.Id == replacement.UserSessionId
                            && x.UserId == replacement.UserId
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
                            ct);

                    if (sessionRows == 0)
                        throw new RotationRejectedException();

                    // 2. Read the resulting session expiration.
                    var sessionExpiresAt = await dbContext.UserSessions
                        .Where(x => x.Id == replacement.UserSessionId)
                        .Select(x => x.ExpiresAt)
                        .SingleAsync(ct);

                    if (sessionExpiresAt is null)
                        throw new RotationRejectedException();

                    // 3. Synchronize active refresh-token expiration.
                    await dbContext.RefreshTokens
                        .Where(x =>
                            x.UserId == replacement.UserId
                            && x.UserSessionId == replacement.UserSessionId
                            && x.RevokedAt == null)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                x => x.ExpiresAt,
                                sessionExpiresAt),
                            ct);

                    // 4. Revoke the current refresh token conditionally.
                    var revokedRows = await dbContext.RefreshTokens
                        .Where(x =>
                            x.Id == currentRefreshTokenId
                            && x.UserId == replacement.UserId
                            && x.UserSessionId == replacement.UserSessionId
                            && x.RevokedAt == null)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(
                                x => x.RevokedAt,
                                (DateTimeOffset?)now),
                            ct);

                    if (revokedRows == 0)
                        throw new RotationRejectedException();

                    // 5. Insert the replacement refresh token.
                    replacement.ExpiresAt = sessionExpiresAt.Value;

                    dbContext.RefreshTokens.Add(replacement);

                    await dbContext.SaveChangesAsync(
                        acceptAllChangesOnSuccess: false,
                        ct);

                    attemptedExpiresAt = sessionExpiresAt;

                    return sessionExpiresAt.Value;
                },
                verifySucceeded: IsCommittedAsync,
                cancellationToken: cancellationToken);

            // Accept tracked changes after confirmed success.
            dbContext.ChangeTracker.AcceptAllChanges();

            succeeded = true;

            return result;
        }
        catch (RotationRejectedException)
        {
            // An earlier attempt may have committed despite an
            // unsuccessful initial verification.
            if (attemptedExpiresAt is not null
                && await IsCommittedAsync(cancellationToken))
            {
                dbContext.Entry(replacement).State = EntityState.Unchanged;

                succeeded = true;

                return attemptedExpiresAt;
            }

            return null;
        }
        finally
        {
            if (!succeeded)
                dbContext.Entry(replacement).State = EntityState.Detached;
        }
    }

    private sealed class RotationRejectedException : Exception
    {
    }
}
