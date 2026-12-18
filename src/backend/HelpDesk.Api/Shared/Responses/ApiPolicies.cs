namespace HelpDesk.Shared.Responses;

public sealed class ApiPolicies
{
    // Passwords
    public const string ResetPassword = "Permission:Passwords.Reset";
    public const string ChangePassword = "Permission:Passwords.Change";

    // Roles
    public const string GetUserRoles = "Permission:Roles.Get";
    public const string UpdateUserRole = "Permission:Roles.Update";
    public const string RemoveUserRole = "Permission:Roles.Delete";
    public const string AssignRole = "Permission:Roles.Assign";

    // Modules
    public const string GetUserModules = "Permission:Modules.Get";

    // Permissions
    public const string GetUserPermissions = "Permission:Permissions.Get";

    // Settings
    public const string GetSettings = "Permission:Settings.Get";
    public const string UpdateSettings = "Permission:Settings.Update";

    // Tickets
    public const string GetTickets = "Permission:Tickets.Get";
    public const string CreateTickets = "Permission:Tickets.Create";
    public const string UpdateTickets = "Permission:Tickets.Update";
    public const string DeleteTickets = "Permission:Tickets.Delete";
    public const string AssignTickets = "Permission:Tickets.Assign";
    public const string AssignedTickets = "Permission:Tickets.Assigned";

    // Users
    public const string GetUsers = "Permission:Users.Get";
    public const string CreateUsers = "Permission:Users.Create";
    public const string UpdateUsers = "Permission:Users.Update";
    public const string DeleteUsers = "Permission:Users.Delete";
    public const string AvailableUsers = "Permission:Users.Available";
}
