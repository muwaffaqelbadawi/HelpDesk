using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;

namespace HelpDesk.Shared.Interfaces;

public interface IUserRepository
{
    Task AddAsync(
        ApplicationUser user,
        CancellationToken cancellationToken);

    Task AddAsync(
        ApplicationUser user,
        Employee employee,
        string tempPassword,
        CancellationToken cancellationToken);

    Task CompleteLoginAsync(
        Guid userId,
        ApplicationUserSession userSession,
        ApplicationRefreshToken refreshToken,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    Task AddEmployeeAvailabilityAsync(
        EmployeeAvailability availability,
        CancellationToken cancellationToken);

    Task AddToHistory(
        Guid userId,
        UserHistoryType type,
        DateTimeOffset occurredAt,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        ApplicationUser user,
        Guid currentUserId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        ApplicationUser user,
        CancellationToken cancellationToken);

    Task<int> UpdateAsync(
        Guid currentUserId,
        Guid userId,
        string userName,
        string email,
        string fullEnName,
        string fullArName,
        DateTimeOffset now,
        byte[] userRowVersion,
        byte[] employeeRowVersion,
        CancellationToken cancellationToken);

    Task<int> UpdateAsync(
        Guid userId,
        string userName,
        string email,
        string fullEnName,
        string fullArName,
        DateTimeOffset now,
        byte[] employeeRowVersion,
        byte[] userRowVersion,
        CancellationToken cancellationToken);

    Task<int> UpdatePasswordRelatedPropertiesAsync(
        Guid userId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    Task<int> ResetPasswordAsync(
        Guid userId,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    // UpdateById (after settings)
    Task<int> UpdateByIdAsync(
        Guid userId,
        Guid updaterUserId,
        CancellationToken cancellationToken);

    // ----- Settings -----

    // UpdateFullEnName
    Task<int> UpdateFullEnNameAsync(
        Guid userId,
        string fullEnName,
        CancellationToken cancellationToken);

    // UpdateFullArName
    Task<int> UpdateFullArNameAsync(
        Guid userId,
        string fullEnName,
        CancellationToken cancellationToken);

    // Status
    Task<int> UpdateStatusAsync(
        Guid userId,
        Guid statusId,
        CancellationToken cancellationToken);

    // TimeZone
    Task<int> UpdateTimeZoneAsync(
        Guid userId,
        Guid timeZoneId,
        CancellationToken cancellationToken);

    // Language
    Task<int> UpdatePreferredLanguageAsync(
        Guid userId,
        Guid preferredLanguageId,
        CancellationToken cancellationToken);

    // Branch
    Task<int> UpdateBranchAsync(
        Guid userId,
        Guid departmentId,
        CancellationToken cancellationToken);

    // Department
    Task<int> UpdateDepartmentAsync(
        Guid userId,
        Guid departmentId,
        CancellationToken cancellationToken);

    // Sector
    Task<int> UpdateSectorAsync(
        Guid userId,
        Guid sectorId,
        CancellationToken cancellationToken);

    // Company
    Task<int> UpdateCompanyAsync(
        Guid userId,
        Guid companyId,
        CancellationToken cancellationToken);

    // Country
    Task<int> UpdateCountryAsync(
        Guid userId,
        Guid countryId,
        CancellationToken cancellationToken);

    // PhoneNumber
    Task<int> UpdatePhoneNumberAsync(
        Guid userId,
        string phoneNumber,
        CancellationToken cancellationToken);
}
