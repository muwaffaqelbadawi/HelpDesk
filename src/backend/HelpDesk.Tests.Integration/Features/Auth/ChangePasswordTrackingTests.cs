using HelpDesk.Features.Auth.ChangePassword;
using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Infrastructure.Services.Jwt;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Tests.Integration.Collections;
using HelpDesk.Tests.Integration.Fixtures;
using HelpDesk.Tests.Integration.TestData;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace HelpDesk.Tests.Integration.Features.Auth;

[Collection(nameof(IntegrationTestCollection))]
public sealed class ChangePasswordTrackingTests(HelpDeskApplicationFactory factory)
{
    private const string CurrentPassword = "ExistingPassword123!";
    private const string NewPassword = "UpdatedPassword456!";

    [Fact]
    public async Task ChangePasswordAsync_WithCorrectCurrentPassword_ChangesCredentials()
    {
        var testUser = await CreateTestUserAsync();

        try
        {
            string? originalPasswordHash;
            string? originalSecurityStamp;

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var services = scope.ServiceProvider;
                var reader = services.GetRequiredService<IUserReader>();
                var changePasswordService =
                    services.GetRequiredService<IChangePasswordService>();

                var user = await reader.GetUserWithTimeZoneAsync(
                    testUser.UserId,
                    CancellationToken.None);

                Assert.NotNull(user);
                Assert.NotNull(user.TimeZone);
                originalPasswordHash = user.PasswordHash;
                originalSecurityStamp = user.SecurityStamp;

                var result = await changePasswordService.ChangePasswordAsync(
                    user,
                    CurrentPassword,
                    NewPassword);

                Assert.True(
                    result.Succeeded,
                    string.Join("; ", result.Errors.Select(error => error.Description)));
            }

            await using var verifyScope = factory.Services.CreateAsyncScope();
            var userManager = verifyScope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();
            var updatedUser = await userManager.FindByIdAsync(
                testUser.UserId.ToString());

            Assert.NotNull(updatedUser);
            Assert.NotEqual(originalPasswordHash, updatedUser.PasswordHash);
            Assert.NotEqual(originalSecurityStamp, updatedUser.SecurityStamp);
            Assert.True(await userManager.CheckPasswordAsync(
                updatedUser,
                NewPassword));
            Assert.False(await userManager.CheckPasswordAsync(
                updatedUser,
                CurrentPassword));
        }
        finally
        {
            await DeleteTestUserAsync(testUser.UserId);
        }
    }

    [Fact]
    public async Task ChangePasswordAsync_WithIncorrectCurrentPassword_PreservesCredentials()
    {
        var testUser = await CreateTestUserAsync();

        try
        {
            string? originalPasswordHash;
            string? originalSecurityStamp;

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var services = scope.ServiceProvider;
                var reader = services.GetRequiredService<IUserReader>();
                var changePasswordService =
                    services.GetRequiredService<IChangePasswordService>();

                var user = await reader.GetUserWithTimeZoneAsync(
                    testUser.UserId,
                    CancellationToken.None);

                Assert.NotNull(user);
                Assert.NotNull(user.TimeZone);
                originalPasswordHash = user.PasswordHash;
                originalSecurityStamp = user.SecurityStamp;

                var result = await changePasswordService.ChangePasswordAsync(
                    user,
                    "IncorrectPassword123!",
                    NewPassword);

                Assert.False(result.Succeeded);
                Assert.Contains(result.Errors, error =>
                    error.Code == "PasswordMismatch");
            }

            await using var verifyScope = factory.Services.CreateAsyncScope();
            var userManager = verifyScope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();
            var unchangedUser = await userManager.FindByIdAsync(
                testUser.UserId.ToString());

            Assert.NotNull(unchangedUser);
            Assert.Equal(originalPasswordHash, unchangedUser.PasswordHash);
            Assert.Equal(originalSecurityStamp, unchangedUser.SecurityStamp);
            Assert.True(await userManager.CheckPasswordAsync(
                unchangedUser,
                CurrentPassword));
            Assert.False(await userManager.CheckPasswordAsync(
                unchangedUser,
                NewPassword));
        }
        finally
        {
            await DeleteTestUserAsync(testUser.UserId);
        }
    }

    [Fact]
    public async Task ChangePasswordHandler_UsesTrackedUser_WithoutDuplicateTracking()
    {
        var testUser = await CreateTestUserAsync();

        try
        {
            await using var scope = factory.Services.CreateAsyncScope();
            var services = scope.ServiceProvider;
            var dbContext = services.GetRequiredService<AppDbContext>();
            var userContext = services.GetRequiredService<TestUserContext>();
            var handler = new ChangePasswordHandler(
                userContext,
                services.GetRequiredService<IChangePasswordService>(),
                new TestTokenService(),
                services.GetRequiredService<IUserRepository>(),
                services.GetRequiredService<IUserReader>(),
                services.GetRequiredService<IDateTimeService>(),
                services.GetRequiredService<IDomainEventDispatcher>(),
                services.GetRequiredService<ILogger<ChangePasswordHandler>>());

            var contextId = dbContext.ContextId.InstanceId;
            Assert.Empty(dbContext.ChangeTracker.Entries<ApplicationUser>());

            userContext.GuidUserId = testUser.UserId;

            var response = await handler.HandleAsync(
                new ChangePasswordCommand(
                    CurrentPassword,
                    NewPassword,
                    NewPassword),
                CancellationToken.None);

            Assert.Equal(contextId, dbContext.ContextId.InstanceId);
            Assert.False(string.IsNullOrWhiteSpace(response.Token.AccessToken));
            Assert.False(string.IsNullOrWhiteSpace(response.Token.RefreshToken));

            var trackedUser = Assert.Single(
                dbContext.ChangeTracker.Entries<ApplicationUser>());
            Assert.Equal(testUser.UserId, trackedUser.Entity.Id);
            Assert.Equal(testUser.TimeZoneId, trackedUser.Entity.TimeZone?.Id);

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var updatedUser = await userManager.FindByIdAsync(
                testUser.UserId.ToString());

            Assert.NotNull(updatedUser);
            Assert.True(await userManager.CheckPasswordAsync(
                updatedUser,
                NewPassword));
            Assert.False(await userManager.CheckPasswordAsync(
                updatedUser,
                CurrentPassword));
        }
        finally
        {
            await DeleteTestUserAsync(testUser.UserId);
        }
    }

    private async Task<TestUser> CreateTestUserAsync()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var dbContext = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        var createdById = await dbContext.Users
            .Where(user => user.NormalizedUserName == "SUPERADMIN")
            .Select(user => user.Id)
            .SingleAsync();
        var timeZoneId = await dbContext.TimeZones
            .Select(timeZone => timeZone.Id)
            .FirstAsync();
        var userId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var user = new ApplicationUser
        {
            Id = userId,
            UserName = $"password-change-{userId:N}",
            Email = $"password-change-{userId:N}@example.test",
            EmailConfirmed = true,
            CreatedById = createdById,
            CreatedAt = now,
            MustResetPassword = false,
            TimeZoneId = timeZoneId
        };

        var createResult = await userManager.CreateAsync(
            user,
            CurrentPassword);

        Assert.True(
            createResult.Succeeded,
            string.Join("; ", createResult.Errors.Select(error => error.Description)));

        return new TestUser(userId, timeZoneId);
    }

    private async Task DeleteTestUserAsync(Guid userId)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.RefreshTokens
            .Where(token => token.UserId == userId)
            .ExecuteDeleteAsync();
        await dbContext.Users
            .IgnoreQueryFilters()
            .Where(user => user.Id == userId)
            .ExecuteDeleteAsync();
    }

    private sealed record TestUser(
        Guid UserId,
        Guid TimeZoneId);

    private sealed class TestTokenService : ITokenService
    {
        public Task<TokenResult> IssueAfterPasswordChangeAsync(
            ApplicationUser user,
            Guid sessionId,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new TokenResult(
                "test-access-token",
                "test-refresh-token",
                now.AddHours(1),
                now.AddHours(2)));
        }

        public Task<TokenResult> IssueAfterResetPasswordAsync(
            ApplicationUser user,
            Guid sessionId,
            DateTimeOffset now,
            CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }
    }
}
