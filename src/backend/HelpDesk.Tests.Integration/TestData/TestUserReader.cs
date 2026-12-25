using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Pagination;

namespace HelpDesk.TestData;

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

    public Task<bool> IsTimeZoneExistAndActiveAsync(
        Guid timeZoneId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsLanguageExistAndActiveAsync(
        Guid languageId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsSectorExistAndActiveAsync(
        Guid sectorId,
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

    public Task<bool> IsCountryExistAndActiveAsync(
        Guid countryId,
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

    public Task<bool> IsBranchExistAndActiveAsync(
        Guid branchId,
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

    public Task<string?> GetStatusNameAsync(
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

    public Task<IReadOnlyCollection<EmployeeAvailabilityData>> GetEmployeeAvailabilitiesAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllTimeZonesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetUserTimeZoneAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllLanguagesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetUserLanguageAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllSectorsAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetUserSectorAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllBranchesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetUserBranchAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllDepartmentsAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetUserDepartmentAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllCompaniesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetUserCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<SeedData>> GetAllCountriesAsync(
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<string?> GetUserCountryAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<AuthUserData> GetAuthenticatedUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<string>> GetUserRoleAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
