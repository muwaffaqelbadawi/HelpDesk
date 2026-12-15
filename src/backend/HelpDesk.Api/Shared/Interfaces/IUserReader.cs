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

    // User + FullEnName
    Task<UserWithFullEnNameData?> GetUserWithFullEnNameAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + FullArName
    Task<UserWithFullArNameData?> GetUserWithFullArNameAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + Status
    Task<ApplicationUser?> GetUserWithStatusAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + preferredLanguage
    Task<ApplicationUser?> GetUserWithPreferredLanguageAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + Sector
    Task<ApplicationUser?> GetUserWithSectorAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + Branch
    Task<ApplicationUser?> GetUserWithBranchAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + Department
    Task<ApplicationUser?> GetUserWithDepartmentAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + Company
    Task<ApplicationUser?> GetUserWithCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + Country
    Task<ApplicationUser?> GetUserWithCountryAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + PhoneNumber
    Task<ApplicationUser?> GetUserWithPhoneNumberAsync(
        Guid userId,
        CancellationToken cancellationToken);

    // User + TicketStatus
    Task<UserTicketStatusData?> GetUserWithTicketStatusAsync(
        Guid userId,
        Guid ticketId,
        CancellationToken cancellationToken);

    Task<ApplicationUser?> GetUserByEmailAsync(string email);

    Task<PagedResult<UserAccountData>> GetAllAsync(
        QueryParameters query,
        CancellationToken cancellationToken);

    Task<UserAccountData> GetByIdAsync(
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
    Task<IReadOnlyCollection<SeedData>> GetAllActiveTimeZonesAsync(
        CancellationToken cancellationToken);

    Task<string?> GetTimeZoneNameAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> IsTimeZoneExistAndActiveAsync(
        Guid timeZoneId,
        CancellationToken cancellationToken);

    // Language
    Task<IReadOnlyCollection<SeedData>> GetAllActiveLanguagesAsync(
        CancellationToken cancellationToken);

    Task<bool> IsLanguageExistAndActiveAsync(
        Guid languageId,
        CancellationToken cancellationToken);

    // Sector
    Task<IReadOnlyCollection<SeedData>> GetAllActiveSectorsAsync(
        CancellationToken cancellationToken);

    Task<bool> IsSectorExistAndActiveAsync(
        Guid sectorId,
        CancellationToken cancellationToken);

    // Branche
    Task<IReadOnlyCollection<SeedData>> GetAllActiveBranchesAsync(
        CancellationToken cancellationToken);

    Task<bool> IsBranchExistAndActiveAsync(
        Guid branchId,
        CancellationToken cancellationToken);

    // Department
    Task<Guid?> GetUserDepartmentIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<SeedData>> GetAllActiveDepartmentsAsync(
        CancellationToken cancellationToken);

    Task<bool> IsDepartmentExistAndActiveAsync(
        Guid departmentId,
        CancellationToken cancellationToken);

    // Companies
    Task<IReadOnlyCollection<SeedData>> GetAllActiveCompaniesAsync(
        CancellationToken cancellationToken);

    Task<bool> IsCompanyExistAndActiveAsync(
        Guid companyId,
        CancellationToken cancellationToken);

    // Country
    Task<IReadOnlyCollection<SeedData>> GetAllActiveCountriesAsync(
        CancellationToken cancellationToken);

    Task<bool> IsCountryExistAndActiveAsync(
       Guid countryId,
       CancellationToken cancellationToken);

    // Status
    Task<string?> GetStatusNameAsync(
        Guid userId,
        CancellationToken cancellationToken);
}
