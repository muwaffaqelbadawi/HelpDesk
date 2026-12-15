using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Pagination;

namespace HelpDesk.Tests.Integration.TestData;

internal sealed class TestUserReader(ApplicationUser user) : IUserReader
{
    public Task<bool> GetMustResetPasswordAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserAsync(string userId)
    {
        return Task.FromResult<ApplicationUser?>(user);
    }

    public Task<ApplicationUser?> GetUserByEmailAsync(string email)
    {
        throw new NotSupportedException();
    }

    public Task<PagedResult<UserAccountData>> GetAllAsync(
        QueryParameters query,
        CancellationToken cancellationToken)
    {
        throw new NotSupportedException();
    }

    public Task<UserAccountData> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotSupportedException();
    }

    public Task<UserAccountRowVersionData> GetNewRowVersionAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotSupportedException();
    }

    public Task<bool> IsEmployee(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotSupportedException();
    }

    public Task<bool> IsTimeZoneExistAsync(
        Guid timeZoneId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<string>> GetActiveTimeZonesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsTimeZoneExistAndActiveAsync(
        Guid timeZoneId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserWithPreferredLanguageAsync(
        Guid userId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsLanguageExistAndActiveAsync(
        Guid languageId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllActiveSectorsAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsSectorExistAndActiveAsync(
        Guid sectorId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllActiveDepartmentsAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsDepartmentExistAndActiveAsync(
        Guid departmentId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllActiveCountriesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsCountryExistAndActiveAsync(
        Guid countryId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserWithSectorAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserWithDepartmentAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserWithCountryAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserWithPhoneNumberAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Guid?> GetUserDepartmentIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllActiveBranchesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsBranchExistAndActiveAsync(
        Guid branchId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllActiveCompaniesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsCompanyExistAndActiveAsync(
        Guid companyId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserWithBranchAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserWithCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllActiveTimeZonesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllActiveLanguagesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<UserWithFullEnNameData?> GetUserWithFullEnNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<UserWithFullArNameData?> GetUserWithFullArNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetFullEnNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetFullArNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<UserTicketStatusData?> GetUserWithTicketStatusAsync(
        Guid userId,
        Guid ticketId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetStatusNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<ApplicationUser?> GetUserWithStatusAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetTimeZoneNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<Employee?> GetEmployeeByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<EmployeeAvailabilityData?> GetEmployeeAvailabilityAsync(
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<EmployeeAvailabilityData>?> GetEmployeeAvailabilitiesAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
