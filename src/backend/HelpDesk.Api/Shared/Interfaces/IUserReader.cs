using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Pagination;

namespace HelpDesk.Shared.Interfaces;

public interface IUserReader
{
    // MustResetPassword flag
    Task<bool> GetMustResetPasswordAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User
    Task<ApplicationUser?> GetUserAsync(string userId);

    Task<ApplicationUser?> GetUserByEmailAsync(string email);

    Task<PagedResult<UserAccountData>> GetAllAsync(
        QueryParameters query,
        CancellationToken cancellationToken);

    Task<UserAccountData> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<AuthUserData> GetAuthenticatedUserAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<Employee?> GetEmployeeByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<EmployeeAvailabilityData>> GetEmployeeAvailabilitiesAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<UserAccountRowVersionData> GetNewRowVersionAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsEmployee(
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetUserRoleAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // ----- Settings -----

    // FullEnName
    Task<string?> GetFullEnNameAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // FirstArName
    Task<string?> GetFullArNameAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // TimeZone
    Task<IReadOnlyCollection<SeedData>> GetAllTimeZonesAsync(
        CancellationToken cancellationToken);

    Task<string?> GetUserTimeZoneAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<string?> GetTimeZoneNameAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsTimeZoneExistAndActiveAsync(
        Guid timeZoneId,
        CancellationToken cancellationToken);

    // Language
    Task<IReadOnlyCollection<SeedData>> GetAllLanguagesAsync(
        CancellationToken cancellationToken);

    Task<string?> GetUserLanguageAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsLanguageExistAndActiveAsync(
        Guid languageId,
        CancellationToken cancellationToken);

    // Sector
    Task<IReadOnlyCollection<SeedData>> GetAllSectorsAsync(
        CancellationToken cancellationToken);

    Task<string?> GetUserSectorAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsSectorExistAndActiveAsync(
        Guid sectorId,
        CancellationToken cancellationToken);

    // Branches
    Task<IReadOnlyCollection<SeedData>> GetAllBranchesAsync(
        CancellationToken cancellationToken);

    Task<string?> GetUserBranchAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsBranchExistAndActiveAsync(
        Guid branchId,
        CancellationToken cancellationToken);

    // Department
    Task<Guid?> GetUserDepartmentIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<SeedData>> GetAllDepartmentsAsync(
        CancellationToken cancellationToken);

    Task<string?> GetUserDepartmentAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsDepartmentExistAndActiveAsync(
        Guid departmentId,
        CancellationToken cancellationToken);

    // Companies
    Task<IReadOnlyCollection<SeedData>> GetAllCompaniesAsync(
        CancellationToken cancellationToken);

    Task<string?> GetUserCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsCompanyExistAndActiveAsync(
        Guid companyId,
        CancellationToken cancellationToken);

    // Countries
    Task<IReadOnlyCollection<SeedData>> GetAllCountriesAsync(
        CancellationToken cancellationToken);

    Task<string?> GetUserCountryAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsCountryExistAndActiveAsync(
       Guid countryId,
       CancellationToken cancellationToken);

    // User status
    Task<string?> GetStatusNameAsync(
        Guid userId,
        CancellationToken cancellationToken);
}
