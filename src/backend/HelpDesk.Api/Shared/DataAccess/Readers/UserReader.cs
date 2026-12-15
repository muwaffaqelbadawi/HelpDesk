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
    // MustResetPassword flag
    public Task<bool> GetMustResetPasswordAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(u => u.Id == userId)
            .Select(u => u.MustResetPassword)
            .SingleAsync(cancellationToken);
    }

    // User
    public async Task<ApplicationUser?> GetUserAsync(string userId)
    {
        return await userManager.FindByIdAsync(userId);
    }

    // User + FullEnName
    public Task<UserWithFullEnNameData?> GetUserWithFullEnNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
        .Where(u => u.Id == userId)
        .Select(u => new UserWithFullEnNameData
        {
            User = u,
            FullEnName = u.Employee == null
                ? null
                : u.Employee.FullArName
        })
        .SingleOrDefaultAsync(cancellationToken);
    }

    // User + FullArName
    public Task<UserWithFullArNameData?> GetUserWithFullArNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
        .AsNoTracking()
        .Where(u => u.Id == userId)
        .Select(u => new UserWithFullArNameData
        {
            User = u,
            FullArName = u.Employee == null
                ? null
                : u.Employee.FullArName
        })
        .SingleOrDefaultAsync(cancellationToken);
    }

    // User + Status
    public Task<ApplicationUser?> GetUserWithStatusAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .AsNoTracking()
            .Include(u => u.Status)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);
    }

    // User + PreferredLanguage
    public async Task<ApplicationUser?> GetUserWithPreferredLanguageAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Include(u => u.PreferredLanguage)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);
    }

    // User + Sector
    public async Task<ApplicationUser?> GetUserWithSectorAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Include(u => u.Employee)
            .ThenInclude(e => e!.Sector)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);
    }

    // User + Branch
    public async Task<ApplicationUser?> GetUserWithBranchAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Include(u => u.Employee)
            .ThenInclude(e => e!.Branch)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);
    }

    // User + Department
    public Task<ApplicationUser?> GetUserWithDepartmentAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .AsNoTracking()
            .Include(u => u.Employee)
                .ThenInclude(e => e!.Department)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);
    }

    // User + Company
    public async Task<ApplicationUser?> GetUserWithCompanyAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Include(u => u.Employee)
            .ThenInclude(e => e!.Company)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);
    }

    // User + Country
    public async Task<ApplicationUser?> GetUserWithCountryAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Include(u => u.Employee)
            .ThenInclude(e => e!.Country)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);
    }

    // User + PhoneNumber
    public Task<ApplicationUser?> GetUserWithPhoneNumberAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Include(u => u.Employee)
            .ThenInclude(e => e!.Country)
            .SingleOrDefaultAsync(
                u => u.Id == userId,
                cancellationToken);
    }

    // User + TicketStatus
    public Task<UserTicketStatusData?> GetUserWithTicketStatusAsync(
        Guid userId,
        Guid ticketId,
        CancellationToken cancellationToken)
    {
        return dbContext.Tickets
            .Where(t => t.Id == ticketId &&
                        t.CreatedById == userId)
            .Select(t => new UserTicketStatusData
            {
                User = t.CreatedBy,
                StatusName = t.Status!.Name
            })
            .SingleOrDefaultAsync(cancellationToken);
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
            .OrderByDescending(u => u.CreatedAt)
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
            .Where(u => u.Id == userId)
            .SelectUserAccount()
            .SingleAsync(cancellationToken);
    }

    public async Task<Employee?> GetEmployeeByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Employees
            .FirstOrDefaultAsync(
                e => e.UserId == userId,
                cancellationToken);
    }

    public async Task<IReadOnlyCollection<EmployeeAvailabilityData>> GetEmployeeAvailabilitiesAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.EmployeeAvailabilities
            .Where(availability => availability.Employee.UserId == userId)
            .Select(a => new EmployeeAvailabilityData
            {
                Status = a.Status,
                Reason = a.Reason,
                StartsAt = a.StartsAt,
                EndsAt = a.EndsAt,
                Message = a.Message
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<UserAccountRowVersionData> GetNewRowVersionAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Where(u => u.Id == userId)
            .Select(u => new UserAccountRowVersionData
            {
                UserRowVersion = u.RowVersion,
                EmployeeRowVersion = u.Employee!.RowVersion
            })
            .SingleAsync(cancellationToken);
    }

    public Task<bool> IsEmployee(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .AnyAsync(
                u => u.Id == userId && u.Employee != null,
                cancellationToken);
    }

    // ----- Seeders -----

    // Get user FullEnName
    public Task<string?> GetFullEnNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Employees
            .Where(e => e.UserId == userId)
            .Select(e => e.FullEnName)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // Get user FullArName
    public Task<string?> GetFullArNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Employees
            .Where(e => e.UserId == userId)
            .Select(e => e.FullArName)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // TimeZone (GetAllActive)
    public async Task<IReadOnlyCollection<SeedData>> GetAllActiveTimeZonesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.TimeZones
            .Where(t => t.IsActive)
            .OrderBy(t => t.Name)
            .Select(t => new SeedData
            {
                Id = t.Id,
                Name = t.Name
            })
            .ToListAsync(cancellationToken);
    }

    // TimeZone (Name)
    public Task<string?> GetTimeZoneNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(u => u.Id == userId)
            .Select(u => u.TimeZone == null ? null : u.TimeZone.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // TimeZone (ExistAndActive)
    public Task<bool> IsTimeZoneExistAndActiveAsync(
        Guid timeZoneId,
        CancellationToken cancellationToken)
    {
        return dbContext.TimeZones
        .AnyAsync(
            t => t.Id == timeZoneId && t.IsActive,
            cancellationToken);
    }

    // Language (GetAllActive)
    public async Task<IReadOnlyCollection<SeedData>> GetAllActiveLanguagesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Languages
            .Where(l => l.IsActive)
            .OrderBy(l => l.Name)
            .Select(l => new SeedData
            {
                Id = l.Id,
                Name = l.Name
            })
            .ToListAsync(cancellationToken);
    }

    // Language (ExistAndActive)
    public Task<bool> IsLanguageExistAndActiveAsync(
        Guid languageId,
        CancellationToken cancellationToken)
    {
        return dbContext.Languages
        .AnyAsync(
            t => t.Id == languageId && t.IsActive,
            cancellationToken);
    }

    // Sector (GetAllActive)
    public async Task<IReadOnlyCollection<SeedData>> GetAllActiveSectorsAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Sectors
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new SeedData
            {
                Id = s.Id,
                Name = s.Name
            })
            .ToListAsync(cancellationToken);
    }

    // Sector (ExistAndActive)
    public Task<bool> IsSectorExistAndActiveAsync(
        Guid selectorId,
        CancellationToken cancellationToken)
    {
        return dbContext.Sectors
        .AnyAsync(
            s => s.Id == selectorId && s.IsActive,
            cancellationToken);
    }

    // Department (GetAllActive)
    public async Task<IReadOnlyCollection<SeedData>> GetAllActiveDepartmentsAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Departments
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .Select(d => new SeedData
            {
                Id = d.Id,
                Name = d.Name
            })
            .ToListAsync(cancellationToken);
    }

    // Department (ExistAndActive)
    public Task<bool> IsDepartmentExistAndActiveAsync(
        Guid departmentId,
        CancellationToken cancellationToken)
    {
        return dbContext.Departments
        .AnyAsync(
            d => d.Id == departmentId && d.IsActive,
            cancellationToken);
    }

    // Get user department
    public Task<Guid?> GetUserDepartmentIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Departments
            .Where(d => d.Employees.Any(e => e.UserId == userId))
            .Select(d => (Guid?)d.Id)
            .SingleOrDefaultAsync(cancellationToken);
    }

    // Branch (GetAllActive)
    public async Task<IReadOnlyCollection<SeedData>> GetAllActiveBranchesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Branches
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .Select(d => new SeedData
            {
                Id = d.Id,
                Name = d.Name
            })
            .ToListAsync(cancellationToken);
    }

    // Branch (ExistAndActive)
    public Task<bool> IsBranchExistAndActiveAsync(
        Guid branchId,
        CancellationToken cancellationToken)
    {
        return dbContext.Branches
        .AnyAsync(
            d => d.Id == branchId && d.IsActive,
            cancellationToken);
    }

    // Company (GetAllActive)
    public async Task<IReadOnlyCollection<SeedData>> GetAllActiveCompaniesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Companies
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .Select(d => new SeedData
            {
                Id = d.Id,
                Name = d.Name
            })
            .ToListAsync(cancellationToken);
    }

    // Company (ExistAndActive)
    public Task<bool> IsCompanyExistAndActiveAsync(
        Guid companyId,
        CancellationToken cancellationToken)
    {
        return dbContext.Companies
        .AnyAsync(
            d => d.Id == companyId && d.IsActive,
            cancellationToken);
    }

    // Country (GetAllActive)
    public async Task<IReadOnlyCollection<SeedData>> GetAllActiveCountriesAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.Countries
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new SeedData
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync(cancellationToken);
    }

    // Country (ExistAndActive)
    public Task<bool> IsCountryExistAndActiveAsync(
        Guid countryId,
        CancellationToken cancellationToken)
    {
        return dbContext.Countries
            .AnyAsync(
                c => c.Id == countryId && c.IsActive,
                cancellationToken);
    }

    // User Status
    public Task<string?> GetStatusNameAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return dbContext.Users
            .Where(u => u.Id == userId)
            .Select(u => u.Status == null ? null : u.Status.Name)
            .SingleOrDefaultAsync(cancellationToken);
    }
}
