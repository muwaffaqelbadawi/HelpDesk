using HelpDesk.Features.Users.Create;
using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.UserStatuses;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Tests.Integration.Collections;
using HelpDesk.Tests.Integration.Fixtures;
using HelpDesk.Tests.Integration.TestData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace HelpDesk.Tests.Integration.Features.Users.Create;

[Collection(nameof(IntegrationTestCollection))]
public sealed class CreateUserAccountTests(HelpDeskApplicationFactory factory)
{
    [Fact]
    public async Task Should_create_user_account()
    {
        var command = TestUser.CreateUserCommand();

        Guid? superadminId = null;

        var originalMustResetPassword = false;

        try
        {
            await using var scope = factory.Services.CreateAsyncScope();

            var services = scope.ServiceProvider;

            var db = services.GetRequiredService<AppDbContext>();

            var handler = services.GetRequiredService<
                ICommandHandler<CreateUserAccountCommand, CreateUserAccountResponse>>();

            var testUserContext = services.GetRequiredService<TestUserContext>();

            var superadmin = await db.Users
                .SingleAsync(
                    x => x.NormalizedUserName == "SUPERADMIN",
                    CancellationToken.None);

            superadminId = superadmin.Id;

            originalMustResetPassword = superadmin.MustResetPassword;

            superadmin.MustResetPassword = false;

            await db.SaveChangesAsync(CancellationToken.None);

            testUserContext.GuidUserId = superadmin.Id;

            var response = await handler.HandleAsync(
                command,
                CancellationToken.None);

            var user = await db.Users
                .SingleAsync(
                    x => x.UserName == command.UserName,
                    CancellationToken.None);

            var employee = await db.Employees
                .SingleAsync(
                    x => x.UserId == user.Id,
                    CancellationToken.None);

            var account = response.UserAccountData;

            var accountEmployee = Assert.IsType<EmployeeData>(account.Employee);

            var databaseName = await db.Database
                .SqlQueryRaw<string>("SELECT DB_NAME() AS [Value]")
                .SingleAsync(TestContext.Current.CancellationToken);

            Assert.Equal(user.Id, account.UserId);
            Assert.Equal(command.UserName, user.UserName);
            Assert.Equal(command.UserName, account.UserName);
            Assert.Equal(command.Email, user.Email);
            Assert.Equal(command.Email, account.Email);
            Assert.Equal(UserStatusIds.Active, user.StatusId);
            Assert.True(user.MustResetPassword);
            Assert.True(account.MustResetPassword);
            Assert.Null(user.LastPasswordChangedAt);
            Assert.Null(account.TimeZoneId);
            Assert.Null(account.PreferredLanguageId);
            Assert.Empty(account.Roles);
            Assert.Equal(employee.Id, accountEmployee.EmployeeId);
            Assert.Equal(user.Id, employee.UserId);
            Assert.Equal(superadmin.Id, user.CreatedById);
            Assert.Equal(superadmin.Id, employee.CreatedById);
            Assert.Equal(command.FullEnName, employee.FullEnName);
            Assert.Equal(command.FullEnName, accountEmployee.FullEnName);
            Assert.Equal(command.FullArName, employee.FullArName);
            Assert.Equal(command.FullArName, accountEmployee.FullArName);
            Assert.False(string.IsNullOrWhiteSpace(employee.Number));
            Assert.Equal(employee.Number, accountEmployee.EmployeeNumber);
            Assert.Equal(user.CreatedAt, employee.CreatedAt);

            Assert.Equal("HelpDesk_IntegrationTests", databaseName);
        }
        finally
        {
            if (superadminId is Guid userId)
            {
                try
                {
                    var createdUserId = await DeleteCreatedUserDataAsync(command.UserName);

                    await using var verifyScope = factory.Services.CreateAsyncScope();
                    var db = verifyScope.ServiceProvider.GetRequiredService<AppDbContext>();

                    Assert.Null(await db.Users
                        .IgnoreQueryFilters()
                        .Where(x => x.UserName == command.UserName)
                        .Select(x => (Guid?)x.Id)
                        .SingleOrDefaultAsync(CancellationToken.None));

                    if (createdUserId is Guid createdId)
                    {
                        Assert.False(await db.Employees
                            .IgnoreQueryFilters()
                            .AnyAsync(x => x.UserId == createdId, CancellationToken.None));
                        Assert.False(await db.UserHistories
                            .IgnoreQueryFilters()
                            .AnyAsync(x => x.UserId == createdId, CancellationToken.None));
                    }
                }
                finally
                {
                    await RestoreSuperadminMustResetPasswordAsync(
                        userId,
                        originalMustResetPassword);

                    await using var verifyScope = factory.Services.CreateAsyncScope();

                    var db = verifyScope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var restoredValue = await db.Users
                        .IgnoreQueryFilters()
                        .Where(x => x.Id == userId)
                        .Select(x => x.MustResetPassword)
                        .SingleAsync(CancellationToken.None);

                    Assert.Equal(originalMustResetPassword, restoredValue);
                }
            }
        }
    }

    private async Task<Guid?> DeleteCreatedUserDataAsync(string userName)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var userId = await db.Users
            .IgnoreQueryFilters()
            .Where(x => x.UserName == userName)
            .Select(x => (Guid?)x.Id)
            .SingleOrDefaultAsync(CancellationToken.None);

        if (userId is null)
        {
            return null;
        }

        await db.UserHistories
            .IgnoreQueryFilters()
            .Where(x => x.UserId == userId)
            .ExecuteDeleteAsync(CancellationToken.None);

        await db.Employees
            .IgnoreQueryFilters()
            .Where(x => x.UserId == userId)
            .ExecuteDeleteAsync(CancellationToken.None);

        await db.Users
            .IgnoreQueryFilters()
            .Where(x => x.Id == userId)
            .ExecuteDeleteAsync(CancellationToken.None);

        return userId;
    }

    private async Task RestoreSuperadminMustResetPasswordAsync(
        Guid userId,
        bool mustResetPassword)
    {
        await using var scope = factory.Services.CreateAsyncScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var superadmin = await db.Users
            .IgnoreQueryFilters()
            .SingleAsync(x => x.Id == userId, CancellationToken.None);

        superadmin.MustResetPassword = mustResetPassword;

        await db.SaveChangesAsync(CancellationToken.None);
    }
}
