using HelpDesk.Features.Settings.Users.UserSettings;
using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Shared.DataAccess.Repositories;

public sealed class UserSettingsRepository(AppDbContext dbContext) : IUserSettingsRepository
{
    public async Task UpdateAsync(
        UserSettingsCommand command,
        CancellationToken cancellationToken)
    {
        var hasUserSettings =
            command.PreferredLanguageId is not null ||
            command.PhoneNumber is not null ||
            command.TimeZoneId is not null;

        var hasEmployeeSettings =
            command.CountryId is not null ||
            command.FullArName is not null ||
            command.FullEnName is not null;

        if (!hasUserSettings && !hasEmployeeSettings)
        {
            return;
        }

        var strategy = dbContext.Database.CreateExecutionStrategy();

        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            if (hasUserSettings)
            {
                await dbContext.Users
                    .Where(user => user.Id == command.UserId)
                    .ExecuteUpdateAsync(
                        setters =>
                        {
                            if (command.PreferredLanguageId is Guid languageId)
                            {
                                setters.SetProperty(
                                    user => user.PreferredLanguageId,
                                    languageId);
                            }

                            if (command.PhoneNumber is { } phoneNumber)
                            {
                                setters.SetProperty(
                                    user => user.PhoneNumber,
                                    phoneNumber);
                            }

                            if (command.TimeZoneId is Guid timeZoneId)
                            {
                                setters.SetProperty(
                                    user => user.TimeZoneId,
                                    timeZoneId);
                            }
                        },
                        cancellationToken);
            }

            if (hasEmployeeSettings)
            {
                await dbContext.Employees
                    .Where(employee => employee.UserId == command.UserId)
                    .ExecuteUpdateAsync(
                        setters =>
                        {
                            if (command.CountryId is Guid countryId)
                            {
                                setters.SetProperty(
                                    employee => employee.CountryId,
                                    countryId);
                            }

                            if (command.FullArName is { } fullArName)
                            {
                                setters.SetProperty(
                                    employee => employee.FullArName,
                                    fullArName);
                            }

                            if (command.FullEnName is { } fullEnName)
                            {
                                setters.SetProperty(
                                    employee => employee.FullEnName,
                                    fullEnName);
                            }
                        },
                        cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        });
    }
}
