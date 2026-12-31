using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Shared.DataAccess.Repositories;

public sealed class SuperadminRepository(
    UserManager<ApplicationUser> userManager,
    AppDbContext dbContext,
    ILogger<SuperadminRepository> logger)
        : ISuperadminRepository
{
    public async Task AddAsync(
        ApplicationUser superadmin,
        string tempPassword,
        ApplicationUserRole superadminRoleEntity,
        CancellationToken cancellationToken)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            var superadminResult = await userManager.CreateAsync(
                superadmin,
                tempPassword);

            if (!superadminResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    superadminResult.Errors.Select(error => error.Description));

                logger.LogWarning(
                    "Failed to create superadmin. Errors: {Errors}",
                    errors);

                throw new InvalidOperationException(errors);
            }

            dbContext.UserRoles.Add(superadminRoleEntity);

            await dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        });
    }
}
