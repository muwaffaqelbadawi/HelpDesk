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
    public const string SetTimeZone = "Set user time zones.";

    // Language
    public const string GetAllLanguages = "Returns all active languages.";
    public const string SetLanguage = "Set user languages.";

    // Sector
    public const string GetAllSectors = "Returns all active sectors.";
    public const string SetSector = "Set user sector.";

    // Department
    public const string GetAllDepartments = "Returns all active departments.";
    public const string SetDepartment = "Set user department.";

    // Company
    public const string GetAllCompanies = "Returns all active companies.";
    public const string SetCompany = "Set user company.";

    // Country
    public const string GetAllCountries = "Returns all active countries.";
    public const string SetCountry = "Set user country.";

    // PhoneNumber
    public const string SetPhoneNumber = "Set user phone number.";

    // Roles
    public const string AssignRole = "Assign a role to the user.";
    public const string GetRoles = "Returns all user roles.";
    public const string UpdateRole = "Update user role.";
    public const string DeleteRole = "Delete user role.";

    // Modules
    public const string GetModules = "Get all user modules.";

    // Permissions
    public const string GetPermissions = "Get all user permissions.";

    // Branches
    public const string GetBranches = "Get all user branches.";
    public const string SetBranch = "Set user branch.";

    // Tickets
    public const string SetTicketStatus = "Set ticket status.";
    public const string SetTicketPriority = "Set ticket priority.";
    public const string GetAllTickets = "Get all tickets.";
    public const string GetTickets = "Get tickets.";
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
    public const string SetFullEnName = "Set user English name.";
    public const string GetFullArName = "Get user Arabic name.";
    public const string SetFullArName = "Set use Arabic name.";
    public const string SetUserStatus = "Set user status name.";

    // Employees
    public const string GetAvailability = "Get employee availability.";
    public const string CreateAvailability = "Create employee availability.";

    // DataImport
    public const string ImportData = "Import the data from attached storage.";

    // TestEmail
    public const string TestEmail = "Send test email.";
}
