using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Dtos;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.Modules;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.Permissions;
using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.Roles;

namespace HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.RolePermissionModules;

public static class RolePermissionModuleMatrix
{
    public static IReadOnlyCollection<RolePermissionModuleLookupSeed> SuperAdminPermissions =>
    [
        // Auth
        new(RoleIds.SuperAdmin, ModuleIds.Auth, PermissionIds.Get),
        new(RoleIds.SuperAdmin, ModuleIds.Auth, PermissionIds.Create),
        new(RoleIds.SuperAdmin, ModuleIds.Auth, PermissionIds.Update),
        new(RoleIds.SuperAdmin, ModuleIds.Auth, PermissionIds.Delete),

        // Settings
        new(RoleIds.SuperAdmin, ModuleIds.Settings, PermissionIds.Get),
        new(RoleIds.SuperAdmin, ModuleIds.Settings, PermissionIds.Set),
        
        // Tickets
        new(RoleIds.SuperAdmin, ModuleIds.Tickets, PermissionIds.Get),
        new(RoleIds.SuperAdmin, ModuleIds.Tickets, PermissionIds.Create),
        new(RoleIds.SuperAdmin, ModuleIds.Tickets, PermissionIds.Update),
        new(RoleIds.SuperAdmin, ModuleIds.Tickets, PermissionIds.Delete),
        new(RoleIds.SuperAdmin, ModuleIds.Tickets, PermissionIds.Assign),
        new(RoleIds.SuperAdmin, ModuleIds.Tickets, PermissionIds.Assigned),

        // Users
        new(RoleIds.SuperAdmin, ModuleIds.Users, PermissionIds.Get),
        new(RoleIds.SuperAdmin, ModuleIds.Users, PermissionIds.Create),
        new(RoleIds.SuperAdmin, ModuleIds.Users, PermissionIds.Update),
        new(RoleIds.SuperAdmin, ModuleIds.Users, PermissionIds.Delete),
        new(RoleIds.SuperAdmin, ModuleIds.Roles, PermissionIds.Assign),
        new(RoleIds.SuperAdmin, ModuleIds.Users, PermissionIds.Available),
    ];

    public static IEnumerable<RolePermissionModuleLookupSeed> SupportPermissions =>
    [
        new(RoleIds.Support, ModuleIds.Users, PermissionIds.Available),
        new(RoleIds.Support, ModuleIds.Tickets, PermissionIds.Get),
    ];

    public static IEnumerable<RolePermissionModuleLookupSeed> AdminPermissions =>
    [

    ];

    public static IEnumerable<RolePermissionModuleLookupSeed> CustomerPermissions =>
    [

    ];

    public static IEnumerable<RolePermissionModuleLookupSeed> AgentPermissions =>
    [

    ];
}
