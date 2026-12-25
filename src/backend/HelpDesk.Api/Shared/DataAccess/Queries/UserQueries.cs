using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Shared.DataAccess.Queries;

public static class UserQueries
{
    public static IQueryable<UserAccountData> SelectUserAccount(
        this IQueryable<ApplicationUser> query)
    {
        return query.Select(
            u => new UserAccountData
            {
                UserId = u.Id,
                UserName = u.UserName ?? string.Empty,
                Email = u.Email ?? string.Empty,

                TimeZoneId = u.TimeZoneId,

                TimeZone = u.TimeZone != null
                    ? u.TimeZone.Name
                    : null,

                PreferredLanguageId = u.PreferredLanguageId,

                PreferredLanguage = u.PreferredLanguage != null
                        ? u.PreferredLanguage.Name
                        : null,

                Roles = u.UserRoles
                    .Where(ur => ur.RemovedAt == null)
                    .Select(ur => ur.Role.Name ?? string.Empty)
                    .ToList(),

                MustResetPassword = u.MustResetPassword,
                RowVersion = u.RowVersion,

                Employee = u.Employee != null
                ? new EmployeeData
                {
                    EmployeeId = u.Employee.Id,
                    EmployeeNumber = u.Employee.Number,
                    FullEnName = u.Employee.FullEnName,
                    FullArName = u.Employee.FullArName,
                    JobTitle = u.Employee.JobTitle,

                    DepartmentId = u.Employee.DepartmentId,

                    Department = u.Employee.Department != null
                        ? u.Employee.Department.Name
                        : null,

                    SectorId = u.Employee.SectorId,

                    Sector = u.Employee.Sector != null
                        ? u.Employee.Sector.Name
                        : null,

                    CountryId = u.Employee.CountryId,

                    Country = u.Employee.Country != null
                        ? u.Employee.Country.Name
                        : null,

                    RowVersion = u.Employee.RowVersion
                }
                : null,
            }
        );
    }

    public static IQueryable<EmployeeAvailabilityData> SelectEmployeeAvailability(
        this IQueryable<EmployeeAvailability> query,
        IDateTimeService dateTimeService)
    {
        // Return the current availability

        var now = dateTimeService.UtcNow;

        return query.Select(u => new EmployeeAvailabilityData
        {
            Status = u.Employee != null
                ? u.Employee.Availabilities
                    .Where(a => a.StartsAt <= now && a.EndsAt > now)
                    .Select(a => (AvailabilityStatus?)a.Status)
                    .SingleOrDefault()
                : null,

            Reason = u.Employee != null
                ? u.Employee.Availabilities
                    .Where(a => a.StartsAt <= now && a.EndsAt > now)
                    .Select(a => (AvailabilityReason?)a.Reason)
                    .SingleOrDefault()
                    : null,

            StartsAt = u.Employee != null
                ? u.Employee.Availabilities
                    .Where(a => a.StartsAt <= now && a.EndsAt > now)
                    .Select(a => (DateTimeOffset?)a.StartsAt)
                    .SingleOrDefault()
                    : null,

            EndsAt = u.Employee != null
                ? u.Employee.Availabilities
                    .Where(a => a.StartsAt <= now && a.EndsAt > now)
                    .Select(a => (DateTimeOffset?)a.EndsAt)
                    .SingleOrDefault()
                : null,

            Message = u.Employee != null
                ? u.Employee.Availabilities
                    .Where(a => a.StartsAt <= now && a.EndsAt > now)
                    .Select(a => a.Message)
                    .SingleOrDefault()
                : null
        });
    }

    public static IQueryable<AuthUserData> SelectAuthenticatedUser(
       this IQueryable<ApplicationUser> query)
    {
        return query.Select(
            u => new AuthUserData
            {
                MustResetPassword = u.MustResetPassword,
                Roles = u.UserRoles
                    .Where(ur => ur.RemovedAt == null)
                    .Select(ur => ur.Role.Name ?? string.Empty)
                    .ToList(),
            });
    }
}
