using HelpDesk.Features.Settings.Admin.Branches.Get;
using HelpDesk.Features.Settings.Admin.Branches.Set;
using HelpDesk.Features.Settings.Admin.Companies.Get;
using HelpDesk.Features.Settings.Admin.Companies.Set;
using HelpDesk.Features.Settings.Admin.Departments.Get;
using HelpDesk.Features.Settings.Admin.Departments.Set;
using HelpDesk.Features.Settings.Admin.Modules.GetAll;
using HelpDesk.Features.Settings.Admin.Permissions.GetAll;
using HelpDesk.Features.Settings.Admin.Roles.Assign;
using HelpDesk.Features.Settings.Admin.Roles.Delete;
using HelpDesk.Features.Settings.Admin.Roles.GetAll;
using HelpDesk.Features.Settings.Admin.Roles.Update;
using HelpDesk.Features.Settings.Admin.Sectors.Get;
using HelpDesk.Features.Settings.Admin.Sectors.Set;
using HelpDesk.Features.Settings.Admin.Tickets.Priorities.Get;
using HelpDesk.Features.Settings.Admin.Tickets.Priorities.Set;
using HelpDesk.Features.Settings.Admin.Tickets.Status.Get;
using HelpDesk.Features.Settings.Admin.Tickets.Status.Set;
using HelpDesk.Features.Settings.Admin.Users.Status.Get;
using HelpDesk.Features.Settings.Admin.Users.Status.Set;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Admin;

[ApiController]
[Route("api/admin/settings")]
[Authorize]
public sealed class SettingsController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "Admin"

    // Roles
    // AssignRole
    [Authorize(Policy = "Permission:Settings.Assign")]
    [HttpPost("users/{userId:guid}/roles")]
    [ProducesResponseType<ApiResponse<AssignRoleResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.AssignRole)]
    public async Task<ActionResult<ApiResponse<AssignRoleResponse>>> AssignRole(
        [FromServices] ICommandHandler<AssignRoleCommand, AssignRoleResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] AssignRoleBody body,
        CancellationToken cancellationToken)
    {
        var command = new AssignRoleCommand(
            UserId: userId,
            RoleId: body.RoleId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<AssignRoleResponse>(
            message: ApiMessages.RoleAssigned,
            time: dateTimeService,
            data: result));
    }

    // Roles
    // Get
    [HttpGet("users/{userId:guid}/roles")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetAllUserRolesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetRoles)]
    public async Task<ActionResult<ApiResponse<GetAllUserRolesResponse>>> GetAllUserRoles(
        [FromServices] IQueryHandler<GetAllUserRolesQuery, GetAllUserRolesResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllUserRolesQuery(userId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserRolesResponse>(
            message: ApiMessages.RolesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Roles
    // Update
    [Authorize(Policy = "Permission:Settings.Update")]
    [HttpPut("users/{userId:guid}/roles")]
    [ProducesResponseType<ApiResponse<UpdateRoleResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateRole)]
    public async Task<ActionResult<ApiResponse<UpdateRoleResponse>>> UpdateRole(
         [FromServices] ICommandHandler<UpdateRoleCommand, UpdateRoleResponse> handler,
         [FromRoute] Guid userId,
         [FromBody] UpdateRoleBody body,
         CancellationToken cancellationToken)
    {
        var command = new UpdateRoleCommand(
            UserId: userId,
            RoleId: body.RoleId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<UpdateRoleResponse>(
            message: ApiMessages.RoleUpdated,
            time: dateTimeService,
            data: result));
    }

    // Roles
    // Delete
    [Authorize(Policy = "Permission:Settings.Delete")]
    [HttpDelete("{userId:guid}/roles")]
    [ProducesResponseType(
        statusCode: StatusCodes.Status204NoContent,
        Description = ApiEndpointsDescriptions.DeleteRole)]
    public async Task<IActionResult> DeleteRole(
        [FromServices] ICommandHandler<DeleteRoleCommand> handler,
        [FromRoute] Guid userId,
        [FromBody] DeleteRoleBody body,
        CancellationToken cancellationToken)
    {
        var command = new DeleteRoleCommand(
            UserId: userId,
            RoleId: body.RoleId);

        await handler.HandleAsync(
            command,
            cancellationToken);

        return NoContent();
    }

    // Modules
    // Get
    [HttpGet("users/{userId:guid}/modules")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetAllUserModulesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetModules)]
    public async Task<ActionResult<ApiResponse<GetAllUserModulesResponse>>> GetAllUserModules(
        [FromServices] IQueryHandler<GetAllUserModulesQuery, GetAllUserModulesResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllUserModulesQuery(userId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserModulesResponse>(
            message: ApiMessages.RolesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Permissions
    // Get
    [HttpGet("users/{userId:guid}/permissions")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetAllUserPermissionsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetPermissions)]
    public async Task<ActionResult<ApiResponse<GetAllUserPermissionsResponse>>> GetAllUserPermissions(
        [FromServices] IQueryHandler<GetAllUserPermissionsQuery, GetAllUserPermissionsResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllUserPermissionsQuery(userId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetAllUserPermissionsResponse>(
            message: ApiMessages.RolesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Branches
    // Get
    [HttpGet("get-branches")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetAllBranchesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetBranches)]
    public async Task<ActionResult<ApiResponse<GetAllBranchesResponse>>> GetAllBranches(
        [FromServices] IQueryHandler<GetAllBranchesResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllBranchesResponse>(
            message: ApiMessages.BranchesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Branches
    // Set
    [HttpPut("{userId:guid}/set-branch")]
    [Authorize(Policy = "Permission:Settings.Update")]
    [ProducesResponseType<ApiResponse<SetBranchResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetBranch)]
    public async Task<IActionResult> SetBranche(
        [FromServices] ICommandHandler<SetBranchCommand, SetBranchResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetBranchBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetBranchCommand(
            userId,
            body.BranchId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetBranchResponse>(
            message: ApiMessages.UserBranchSet,
            time: dateTimeService,
            data: result));
    }

    // Departments
    // Get
    [HttpGet("get-departments")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetAllDepartmentsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllDepartments)]
    public async Task<ActionResult<ApiResponse<GetAllDepartmentsResponse>>> GetAllDepartments(
        [FromServices] IQueryHandler<GetAllDepartmentsResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllDepartmentsResponse>(
            message: ApiMessages.DepartmentsRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Departments
    // Set
    [HttpPut("{userId:guid}/set-department")]
    [Authorize(Policy = "Permission:Settings.Update")]
    [ProducesResponseType<ApiResponse<SetDepartmentResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetDepartment)]
    public async Task<ActionResult<ApiResponse<SetDepartmentResponse>>> SetDepartment(
        [FromServices] ICommandHandler<SetDepartmentCommand, SetDepartmentResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetDepartmentBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetDepartmentCommand(
            userId,
            body.DepartmentId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetDepartmentResponse>(
            message: ApiMessages.UserDepartmentSet,
            time: dateTimeService,
            data: result));
    }

    // Sectors
    // Get
    [HttpGet("get-sectors")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetAllSectorsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllSectors)]
    public async Task<ActionResult<ApiResponse<GetAllSectorsResponse>>> GetAllSectors(
        [FromServices] IQueryHandler<GetAllSectorsResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllSectorsResponse>(
            message: ApiMessages.SectorsRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Sectors
    // Set
    [HttpPut("{userId:guid}/set-sector")]
    [Authorize(Policy = "Permission:Settings.Update")]
    [ProducesResponseType<ApiResponse<SetSectorResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetSector)]
    public async Task<ActionResult<ApiResponse<SetSectorResponse>>> SetSector(
        [FromServices] ICommandHandler<SetSectorCommand, SetSectorResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetSectorBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetSectorCommand(
            userId,
            body.SectorId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetSectorResponse>(
            message: ApiMessages.UserSectorSet,
            time: dateTimeService,
            data: result));
    }

    // Companies
    // Get
    [HttpGet("get-companies")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetAllCompaniesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllCompanies)]
    public async Task<ActionResult<ApiResponse<GetAllCompaniesResponse>>> GetAllCompanies(
        [FromServices] IQueryHandler<GetAllCompaniesResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllCompaniesResponse>(
            message: ApiMessages.CompaniesRetrieved,
            time: dateTimeService,
            data: result));
    }

    // Companies
    // Set
    [HttpPut("{userId:guid}/set-company")]
    [Authorize(Policy = "Permission:Settings.Update")]
    [ProducesResponseType<ApiResponse<SetCompanyResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetCompany)]
    public async Task<ActionResult<ApiResponse<SetCompanyResponse>>> SetCompany(
        [FromServices] ICommandHandler<SetCompanyCommand, SetCompanyResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetCompanyBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetCompanyCommand(
            userId,
            body.CompanyId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetCompanyResponse>(
            message: ApiMessages.UserCompanySet,
            time: dateTimeService,
            data: result));
    }

    // TicketPriority
    // Get
    [HttpGet("{userId:guid}/get-ticket-priority")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetTicketPriorityResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetTicketPriority)]
    public async Task<ActionResult<ApiResponse<GetTicketPriorityResponse>>> GetTicketPriority(
        [FromServices] IQueryHandler<GetTicketPriorityQuery, GetTicketPriorityResponse> handler,
        [FromRoute] Guid userId,
        [FromRoute] Guid ticketId,
        CancellationToken cancellationToken)
    {
        var query = new GetTicketPriorityQuery(
            userId,
            ticketId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetTicketPriorityResponse>(
            message: ApiMessages.TicketPriorityRetrieved,
            time: dateTimeService,
            data: result));
    }

    // TicketPriority
    // Set
    [HttpPut("{userId:guid}/set-ticket-priority")]
    [Authorize(Policy = "Permission:Settings.Update")]
    [ProducesResponseType<ApiResponse<SetTicketPriorityResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetTicketPriority)]
    public async Task<ActionResult<ApiResponse<SetTicketPriorityResponse>>> SetTicketPriority(
        [FromServices] ICommandHandler<SetTicketPriorityCommand, SetTicketPriorityResponse> handler,
        [FromRoute] Guid userId,
        [FromRoute] Guid ticketId,
        [FromBody] SetTicketPriorityBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetTicketPriorityCommand(
            userId,
            ticketId,
            body.PriorityId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetTicketPriorityResponse>(
            message: ApiMessages.TicketPrioritySet,
            time: dateTimeService,
            data: result));
    }

    // TicketStatus
    // Get
    [HttpGet("{userId:guid}/get-ticket-status")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetTicketStatusResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetTicketStatus)]
    public async Task<ActionResult<ApiResponse<GetTicketStatusResponse>>> GetTicketStatus(
        [FromServices] IQueryHandler<GetTicketStatusQuery, GetTicketStatusResponse> handler,
        [FromRoute] Guid userId,
        [FromRoute] Guid ticketId,
        CancellationToken cancellationToken)
    {
        var query = new GetTicketStatusQuery(
            userId,
            ticketId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetTicketStatusResponse>(
            message: ApiMessages.TicketStatusRetrieved,
            time: dateTimeService,
            data: result));
    }

    // TicketStatus
    // Set
    [HttpPut("{userId:guid}/set-ticket-status")]
    [Authorize(Policy = "Permission:Settings.Update")]
    [ProducesResponseType<ApiResponse<SetTicketStatusResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetTicketStatus)]
    public async Task<ActionResult<ApiResponse<SetTicketStatusResponse>>> SetTicketStatus(
        [FromServices] ICommandHandler<SetTicketStatusCommand, SetTicketStatusResponse> handler,
        [FromRoute] Guid userId,
        [FromRoute] Guid ticketId,
        [FromBody] SetTicketStatusBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetTicketStatusCommand(
            userId,
            ticketId,
            body.StatusId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetTicketStatusResponse>(
            message: ApiMessages.TicketStatusSet,
            time: dateTimeService,
            data: result));
    }

    // UserStatus
    // Get
    [HttpGet("{userId:guid}/get-user-status")]
    [Authorize(Policy = "Permission:Settings.Get")]
    [ProducesResponseType<ApiResponse<GetUserStatusResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserStatus)]
    public async Task<ActionResult<ApiResponse<GetUserStatusResponse>>> GetUserStatus(
        [FromServices] IQueryHandler<GetUserStatusQuery, GetUserStatusResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetUserStatusQuery(userId);

        var result = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetUserStatusResponse>(
            message: ApiMessages.UserStatusRetrieved,
            time: dateTimeService,
            data: result));
    }

    // UserStatus
    // Set
    [HttpPut("{userId:guid}/set-user-status")]
    [Authorize(Policy = "Permission:Settings.Update")]
    [ProducesResponseType<ApiResponse<SetUserStatusResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.SetUserStatus)]
    public async Task<ActionResult<ApiResponse<SetUserStatusResponse>>> SetUserStatus(
        [FromServices] ICommandHandler<SetUserStatusCommand, SetUserStatusResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetUserStatusBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetUserStatusCommand(
            userId,
            body.StatusId);

        var result = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetUserStatusResponse>(
            message: ApiMessages.UserStatusSet,
            time: dateTimeService,
            data: result));
    }
}
