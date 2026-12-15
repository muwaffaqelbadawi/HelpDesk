using HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Dtos;

namespace HelpDesk.Infrastructure.Services.DataIngestion.Seeding.Seeders.Modules;

public static class ModulesLookup
{
    public static IReadOnlyCollection<LookupSeed> Modules { get; } =
    [
        new(
            Id: ModuleIds.Auth,
            Name: "Auth",
            Code: "AUTH"),

        new(
            Id: ModuleIds.Roles,
            Name: "Roles",
            Code: "ROLES"),

        new(
            Id: ModuleIds.Settings,
            Name: "Settings",
            Code: "SETTINGS"),

        new(
            Id: ModuleIds.Tickets,
            Name: "Tickets",
            Code: "TICKETS"),

        new(
            Id: ModuleIds.Users,
            Name: "Users",
            Code: "USERS"),
    ];
}
