namespace HelpDesk.Shared.Responses;

public static class ApiMessages
{
    // Api info messages
    public const string ApiInfo = "HelpDesk API is running.";

    // Api health messages
    public const string ApiHealthy = "HelpDesk API is healthy.";

    // Authentication messages
    public const string PasswordChanged = "Password changed successfully.";
    public const string ForgotPassword = "If the email exists, a reset link has been sent.";
    public const string Login = "User logged in successfully.";
    public const string Logout = "User logged out successfully.";
    public const string LogoutAll = "User logged out from all devices successfully.";
    public const string TerminateAllOtherUserSessions = "All other sessions has terminated successfully";
    public const string TokenRefreshed = "Token refreshed successfully.";
    public const string PasswordReset = "Password reset successfully.";
    public const string RevokedTokens = "Access token revoked successfully.";

    // Role messages
    public const string RolesRetrieved = "Roles retrieved successfully.";
    public const string RoleAssigned = "Role assigned successfully.";
    public const string RoleUpdated = "Role updated successfully.";

    // Permission messages
    public const string PermissionsRetrieved = "Permissions retrieved successfully.";

    // Module messages
    public const string ModulesRetrieved = "Modules retrieved successfully.";

    // Ticket messages
    public const string TicketRetrieved = "Ticket retrieved successfully.";
    public const string TicketsRetrieved = "All tickets retrieved successfully.";
    public const string MyTicketsRetrieved = "My tickets retrieved successfully.";
    public const string TicketSummary = "Ticket summary retrieved successfully.";
    public const string TicketAssigned = "Ticket assigned successfully.";
    public const string TicketCreated = "Ticket created successfully.";
    public const string TicketUpdated = "Ticket updated successfully.";
    public const string TicketStatusUpdated = "Ticket status updated successfully.";
    public const string TicketPriorityUpdated = "Ticket priority updated successfully.";
    public const string TicketPriorityRetrieved = "Ticket priority retrieved successfully.";
    public const string TicketPrioritiesRetrieved = "Ticket priorities retrieved successfully.";
    public const string TicketStatusesRetrieved = "Ticket statuses retrieved successfully.";
    public const string TicketStatusRetrieved = "Ticket status retrieved successfully.";

    // User messages
    public const string FullEnNameRetrieved = "Users English name retrieved successfully.";
    public const string FullEnNameUpdated = "Users English name updated successfully.";
    public const string FullArNameRetrieved = "Users Arabic name retrieved successfully.";
    public const string FullArNameUpdated = "Users Arabic name updated successfully.";
    public const string UsersRetrieved = "Users retrieved successfully.";
    public const string UserRetrieved = "User retrieved successfully.";
    public const string UserCreated = "User created successfully.";
    public const string UserUpdated = "User updated successfully.";
    public const string UserDeleted = "User deleted successfully.";
    public const string UserStatusRetrieved = "Users status retrieved successfully.";
    public const string UserStatusUpdated = "User status updated successfully.";
    public const string UserTimeZoneUpdated = "User TimeZone updated successfully.";
    public const string UserBranchUpdated = "User branch updated successfully.";
    public const string UserDepartmentUpdated = "User department updated successfully.";
    public const string UserSectorUpdated = "User sector updated successfully.";
    public const string UserCompanyUpdated = "User company updated successfully.";
    public const string UserCountryUpdated = "User country updated successfully.";
    public const string UserPhoneNumberUpdated = "User phone number updated successfully.";
    public const string UserLanguageUpdated = "User language updated successfully.";
    public const string UserTicketRetrieved = "User ticket retrieved successfully.";

    // Employee messages
    public const string AvailabilityRetrieved = "Employee availability retrieved successfully";
    public const string AvailabilityCreated = "Employee availability created successfully";

    // Email messages
    public const string TestEmail = "Test email sent successfully.";

    // Data import messages
    public const string DataImported = "Data imported successfully.";

    // Exceptions
    public const string AuthenticationRequired = "Authentication is required.";
    public const string ValidationException = "One or more validation errors occurred.";

    // ----- Settings -----
    public const string TimeZonesRetrieved = "All TimeZones retrieved successfully.";
    public const string LanguagesRetrieved = "All languages retrieved successfully.";
    public const string DepartmentsRetrieved = "All departments retrieved successfully.";
    public const string UserDepartmentRetrieved = "User department retrieved successfully.";
    public const string SectorsRetrieved = "All sectors retrieved successfully.";
    public const string UserSectorRetrieved = "User sector retrieved successfully.";
    public const string CountriesRetrieved = "All countries retrieved successfully.";
    public const string BranchesRetrieved = "All branches retrieved successfully.";
    public const string CompaniesRetrieved = "All companies retrieved successfully.";
}
