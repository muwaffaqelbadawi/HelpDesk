using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Dtos;

namespace HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.RolePermissionModules;

public static class RolePermissionModulesLookup
{
    public static IReadOnlyCollection<RolePermissionModuleLookupSeed> Maps =>
    [
        .. RolePermissionModuleMatrix.SuperAdminPermissions,
        .. RolePermissionModuleMatrix.SupportPermissions,
    ];
}
