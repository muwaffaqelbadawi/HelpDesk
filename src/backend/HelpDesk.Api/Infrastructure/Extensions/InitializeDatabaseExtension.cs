namespace HelpDesk.Infrastructure.Extensions;

public static class InitializeDatabaseExtension
{
    public static async Task<WebApplication> InitializeDatabaseAsync(
        this WebApplication app,
        CancellationToken cancellationToken)
    {
        await app.ApplyMigrationsAsync(cancellationToken);
        await app.SeedDatabaseAsync(cancellationToken);

        return app;
    }
}
