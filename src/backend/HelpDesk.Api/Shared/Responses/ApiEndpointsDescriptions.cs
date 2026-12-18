namespace HelpDesk.Shared.Responses;

public static class ApiEndpointsDescriptions
{
    // ----- API -----

    // API Info
    public const string GetApiInfo = "Returns the current API info.";

    // API Health
    public const string GetApiHealth = "Returns the current API health check.";


    // ----- Auth -----

    // Login
    public const string LogIn = "Log the user in.";

    // Logout
    public const string LogOut = "Log the user out.";
    public const string LogoutAll = "Log the user out from all devices.";

    // User Session
    public const string TerminateAllOtherSessions = "terminate all other user sessions.";

    // Refresh Token
    public const string RefreshToken = "Refresh the user token.";

    // Change password
    public const string ChangePassword = "Change the user password.";

    // Forget password
    public const string ForgetPassword = "Forget the user password.";

    // Revoke Token
    public const string RevokeToken = "Revoke the user token.";

    // Reset Password
    public const string ResetPassword = "Reset the user password.";


    // ----- Settings -----

    // TimeZone
    public const string GetAllTimeZones = "Returns all active time zones.";
    public const string UpdateUserTimeZone = "Update user time zones.";

    // Language
    public const string GetAllLanguages = "Returns all active languages.";
    public const string UpdateUserLanguage = "Update user languages.";

    // Sector

    public const string GetAllSectors = "Returns all active sectors.";
    public const string UpdateUserSector = "Update user sector.";
    public const string GetUserSector = "Get user sector.";

    // Department
    public const string GetAllDepartments = "Returns all active departments.";
    public const string GetUserDepartment = "Get user department.";
    public const string UpdateUserDepartment = "Update user department.";


    // Company
    public const string GetAllCompanies = "Returns all active companies.";
    public const string UpdateUserCompany = "Update user company.";
    public const string GetUserCompany = "Get user company.";

    // Country
    public const string GetAllCountries = "Returns all active countries.";
    public const string UpdateUserCountry = "Update user country.";

    // PhoneNumber
    public const string UpdateUserPhoneNumber = "Update user phone number.";

    // Roles
    public const string AssignRole = "Assign a role to the user.";
    public const string GetUserRoles = "Returns user roles.";
    public const string UpdateUserRole = "Update user role.";
    public const string RemoveUserRole = "Remove user role.";

    // Modules
    public const string GetUserModules = "Get all user modules.";

    // Permissions
    public const string GetUserPermissions = "Get all user permissions.";

    // Branches
    public const string GetAllBranches = "Get all user branches.";
    public const string GetUserBranch = "Get user branch.";
    public const string UpdateUserBranch = "Update user branch.";

    // Tickets
    public const string GetAllTickets = "Get all tickets.";
    public const string UpdateTicketStatus = "Update ticket status.";
    public const string UpdateTicketPriority = "Update user ticket priority.";
    public const string GetAllTicketPriorities = "Get all ticket priorities.";
    public const string GetAllTicketStatuses = "Get all ticket statuses.";
    public const string CreateTicket = "Create a ticket.";
    public const string UpdateTicket = "Update ticket.";
    public const string DeleteTicket = "Delete ticket.";
    public const string DownloadAttachment = "download attachment.";
    public const string TicketSummary = "Get ticket summary.";
    public const string GetTicketById = "Get ticket by ID.";
    public const string AssignTicket = "Assign ticket.";
    public const string GetAssignedTickets = "Get assigned tickets.";
    public const string GetTicketPriority = "Get ticket priority.";
    public const string GetTicketStatus = "Get ticket status.";

    // Users
    public const string GetUserAccount = "Get the user account.";
    public const string UpdateUserAccount = "Update the user account.";
    public const string GetAllUsers = "Get all users.";
    public const string GetUserById = "Get user ID.";
    public const string GetUserStatus = "Get user status.";
    public const string CreateUser = "Create a user account.";
    public const string DeleteUser = "Delete a user account.";
    public const string GetFullEnName = "Get user English name.";
    public const string UpdateUserFullEnName = "Update user English name.";
    public const string GetFullArName = "Get user Arabic name.";
    public const string UpdateUserFullArName = "Update user Arabic name.";
    public const string UpdateUserStatus = "Update user status name.";
    public const string GetUserTickets = "Get user tickets.";

    // Employees
    public const string GetAvailability = "Get employee availability.";
    public const string CreateAvailability = "Create employee availability.";

    // DataImport
    public const string ImportData = "Import the data from attached storage.";

    // TestEmail
    public const string TestEmail = "Send test email.";
}
