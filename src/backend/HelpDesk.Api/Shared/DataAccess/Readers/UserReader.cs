using HelpDesk.Infrastructure.Database.Data.Business.Entities;
using HelpDesk.Infrastructure.Database.DbContext;
using HelpDesk.Infrastructure.Database.Identity.Auth.Entities;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.DataAccess.Queries;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Pagination;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Shared.DataAccess.Readers;

public sealed class UserReader(
    UserManager<ApplicationUser> userManager,
    AppDbContext dbContext)
        : IUserReader
{
    // Authenticted user
    public Task<AuthUserData> GetAuthenticatedUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(user => user.Id == userId)
            .SelectAuthenticatedUser()
            .SingleAsync(cancellationToken);
    }

    // MustResetPassword flag
    public Task<bool> GetMustResetPasswordAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(user => user.Id == userId)
            .Select(user => user.MustResetPassword)
            .SingleAsync(cancellationToken);
    }

    // User
    public async Task<ApplicationUser?> GetUserAsync(string userId)
    {
        return await userManager.FindByIdAsync(userId);
    }

    public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
    {
        return await userManager.FindByEmailAsync(email);
    }

    public async Task<PagedResult<UserAccountData>> GetAllAsync(
        QueryParameters query,
        CancellationToken cancellationToken)
    {
        var queryable = dbContext.Users
            .AsNoTracking()
            .AsQueryable();

        var totalCount = await queryable.CountAsync(cancellationToken);

        var users = await queryable
            .OrderByDescending(user => user.CreatedAt)
            .Skip(query.Offset)
            .Take(query.PageSize)
            .SelectUserAccount()
            .ToListAsync(cancellationToken);

        var totalPages = TotalPages.Calculate(
            totalCount,
            query.PageSize);

        return new PagedResult<UserAccountData>(
            Items: users,
            PageNumber: query.PageNumber,
            PageSize: query.PageSize,
            TotalCount: totalCount,
            TotalPages: totalPages);
    }

    public Task<UserAccountData> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(user => user.Id == userId)
            .SelectUserAccount()
            .SingleAsync(cancellationToken);
    }

    public async Task<Employee?> GetEmployeeByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Employees
            .FirstOrDefaultAsync(
                employee => employee.UserId == userId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<EmployeeAvailabilityData>> GetEmployeeAvailabilitiesAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.EmployeeAvailabilities
            .Where(availability => availability.Employee.UserId == userId)
            .Select(availability => new EmployeeAvailabilityData
            {
                Status = availability.Status,
                Reason = availability.Reason,
                StartsAt = availability.StartsAt,
                EndsAt = availability.EndsAt,
                Message = availability.Message
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<UserAccountRowVersionData> GetNewRowVersionAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Where(user => user.Id == userId)
            .Select(user => new UserAccountRowVersionData
            {
                UserRowVersion = user.RowVersion,
                EmployeeRowVersion = user.Employee != null ? user.Employee.RowVersion : null
            })
            .SingleAsync(cancellationToken);
    }

    public Task<bool> IsEmployee(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .AnyAsync(
                user => user.Id == userId && user.Employee != null,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<string>> GetUserRoleAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserRoles
            .Where(ur => ur.UserId == userId)
            .Select(ur => ur.Role.Name ?? string.Empty)
            .ToListAsync(cancellationToken);
    }





    // ----- Seeders -----

    // Get user FullEnName
    public Task<string?> GetFullEnNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Employees
            .Where(employee => employee.UserId == userId)
            .Select(employee => employee.FullEnName)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // Get user FullArName
    public Task<string?> GetFullArNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Employees
            .Where(employee => employee.UserId == userId)
            .Select(employee => employee.FullArName)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // TimeZone
    public async Task<IReadOnlyCollection<SeedData>> GetAllTimeZonesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.TimeZones
            .Where(timeZone => timeZone.IsActive)
            .OrderBy(timeZone => timeZone.Name)
            .Select(timeZone => new SeedData
            {
                Id = timeZone.Id,
                Name = timeZone.Name
            })
            .ToListAsync(cancellationToken);
    }

    public Task<string?> GetUserTimeZoneAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(user => user.Id == userId)
            .Select(user => user.TimeZone == null ? null : user.TimeZone.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // TimeZone (Name)
    public Task<string?> GetTimeZoneNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(user => user.Id == userId)
            .Select(user => user.TimeZone == null ? null : user.TimeZone.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // TimeZone (ExistAndActive)
    public Task<bool> IsTimeZoneExistAndActiveAsync(
        Guid timeZoneId,
        CancellationToken cancellationToken)
    {
        return dbContext.TimeZones
        .AnyAsync(
            timeZone => timeZone.Id == timeZoneId && timeZone.IsActive,
            cancellationToken);
    }

    // Language
    public async Task<IReadOnlyCollection<SeedData>> GetAllLanguagesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Languages
            .Where(language => language.IsActive)
            .OrderBy(language => language.Name)
            .Select(language => new SeedData
            {
                Id = language.Id,
                Name = language.Name
            })
            .ToListAsync(cancellationToken);
    }

    public Task<string?> GetUserLanguageAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(u => u.Id == userId)
            .Select(u => u.PreferredLanguage == null ? null : u.PreferredLanguage.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task<bool> IsLanguageExistAndActiveAsync(
        Guid languageId,
        CancellationToken cancellationToken)
    {
        return dbContext.Languages
        .AnyAsync(
            language => language.Id == languageId && language.IsActive,
            cancellationToken);
    }

    // Sector
    public async Task<IReadOnlyCollection<SeedData>> GetAllSectorsAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Sectors
            .Where(sector => sector.IsActive)
            .OrderBy(sector => sector.Name)
            .Select(sector => new SeedData
            {
                Id = sector.Id,
                Name = sector.Name
            })
            .ToListAsync(cancellationToken);
    }

    public Task<string?> GetUserSectorAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Sectors
            .Where(sector => sector.Employees.Any(employee => employee.UserId == userId))
            .Select(sector => sector.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // Sector (ExistAndActive)
    public Task<bool> IsSectorExistAndActiveAsync(
        Guid selectorId,
        CancellationToken cancellationToken)
    {
        return dbContext.Sectors
        .AnyAsync(
            sector => sector.Id == selectorId && sector.IsActive,
            cancellationToken);
    }

    // Department (GetAllActive)
    public async Task<IReadOnlyCollection<SeedData>> GetAllDepartmentsAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Departments
            .Where(department => department.IsActive)
            .OrderBy(department => department.Name)
            .Select(department => new SeedData
            {
                Id = department.Id,
                Name = department.Name
            })
            .ToListAsync(cancellationToken);
    }

    // Department (ExistAndActive)
    public Task<bool> IsDepartmentExistAndActiveAsync(
        Guid departmentId,
        CancellationToken cancellationToken)
    {
        return dbContext.Departments
            .AnyAsync(department => department.Id == departmentId && department.IsActive,
                cancellationToken);
    }

    // Department (Get user department)
    public Task<Guid?> GetUserDepartmentIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Departments
            .Where(department => department.Employees.Any(employee => employee.UserId == userId))
            .Select(department => (Guid?)department.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task<string?> GetUserDepartmentAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Departments
            .Where(department => department.Employees.Any(employee => employee.UserId == userId))
            .Select(department => department.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<SeedData>> GetAllBranchesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .Where(branch => branch.IsActive)
            .OrderBy(branch => branch.Name)
            .Select(branch => new SeedData
            {
                Id = branch.Id,
                Name = branch.Name
            })
            .ToListAsync(cancellationToken);
    }

    // Branch (Get user branch)
    public async Task<string?> GetUserBranchAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .Where(branch => branch.Employees.Any(e => e.UserId == userId))
            .Select(branch => branch.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // Branch (ExistAndActive)
    public Task<bool> IsBranchExistAndActiveAsync(
        Guid branchId,
        CancellationToken cancellationToken)
    {
        return dbContext.Branches
        .AnyAsync(
            branch => branch.Id == branchId && branch.IsActive,
            cancellationToken);
    }

    // Company
    public async Task<IReadOnlyCollection<SeedData>> GetAllCompaniesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Companies
            .Where(company => company.IsActive)
            .OrderBy(company => company.Name)
            .Select(company => new SeedData
            {
                Id = company.Id,
                Name = company.Name
            })
            .ToListAsync(cancellationToken);
    }

    public Task<string?> GetUserCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Companies
            .Where(company => company.Employees.Any(employee => employee.UserId == userId))
            .Select(company => company.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task<bool> IsCompanyExistAndActiveAsync(
        Guid companyId,
        CancellationToken cancellationToken)
    {
        return dbContext.Companies
            .AnyAsync(
                company => company.Id == companyId && company.IsActive,
                cancellationToken);
    }

    // Country
    public async Task<IReadOnlyCollection<SeedData>> GetAllCountriesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Countries
            .Where(country => country.IsActive)
            .OrderBy(country => country.Name)
            .Select(country => new SeedData
            {
                Id = country.Id,
                Name = country.Name
            })
            .ToListAsync(cancellationToken);
    }

    public Task<string?> GetUserCountryAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Countries
            .Where(country => country.Id == userId)
            .Select(country => country.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task<bool> IsCountryExistAndActiveAsync(
        Guid countryId,
        CancellationToken cancellationToken)
    {
        return dbContext.Countries
            .AnyAsync(country => country.Id == countryId && country.IsActive,
                cancellationToken);
    }

    // User Status
    public Task<string?> GetStatusNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(user => user.Id == userId)
            .Select(user => user.Status == null ? null : user.Status.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }
}
