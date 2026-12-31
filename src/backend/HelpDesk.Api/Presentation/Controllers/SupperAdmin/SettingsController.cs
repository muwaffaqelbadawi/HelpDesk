using HelpDesk.Features.Settings.Admin.Tickets.Priorities.Get;
using HelpDesk.Features.Settings.Admin.Tickets.Priorities.GetAll;
using HelpDesk.Features.Settings.Admin.Tickets.Priorities.Set;
using HelpDesk.Features.Settings.Admin.Tickets.Status.GetAll;
using HelpDesk.Features.Settings.Admin.Tickets.Status.Set;
using HelpDesk.Features.Settings.Admin.Users.Branches.Get;
using HelpDesk.Features.Settings.Admin.Users.Branches.GetAll;
using HelpDesk.Features.Settings.Admin.Users.Branches.Set;
using HelpDesk.Features.Settings.Admin.Users.Companies.Get;
using HelpDesk.Features.Settings.Admin.Users.Companies.GetCurrent;
using HelpDesk.Features.Settings.Admin.Users.Companies.Set;
using HelpDesk.Features.Settings.Admin.Users.Departments.Get;
using HelpDesk.Features.Settings.Admin.Users.Departments.GetAll;
using HelpDesk.Features.Settings.Admin.Users.Departments.Set;
using HelpDesk.Features.Settings.Admin.Users.Sectors.Get;
using HelpDesk.Features.Settings.Admin.Users.Sectors.GetCurrent;
using HelpDesk.Features.Settings.Admin.Users.Sectors.Set;
using HelpDesk.Features.Settings.Admin.Users.Status.Get;
using HelpDesk.Features.Settings.Admin.Users.Status.Set;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.SupperAdmin;

[ApiController]
[Route("api/admin")]
[Authorize]
public sealed class SettingsController(IDateTimeService dateTimeService) : ControllerBase
{
    // Role: "SupperAdmin"
    // Module: "Settings"



    // 1- Retrieve all branches:
    // GET api/admin/branches
    [HttpGet("branches")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // success 200
    [ProducesResponseType<ApiResponse<GetAllBranchesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllBranches)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetAllBranchesResponse>>> GetAllBranches(
        [FromServices] IQueryHandler<GetAllBranchesResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllBranchesResponse>(
            message: ApiMessages.BranchesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 2- Retrieve user branch:
    // GET api/admin/users/{userId}/branches
    [HttpGet("users/{userId:guid}/branches")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetUserBranchResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserBranch)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetUserBranchResponse>>> GetUserBranche(
        [FromServices] IQueryHandler<GetUserBranchQuery, GetUserBranchResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(
            new GetUserBranchQuery(userId),
            cancellationToken);

        return Ok(new ApiResponse<GetUserBranchResponse>(
            message: ApiMessages.BranchesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 3- Update user branch:
    // PUT api/admin/users/{userId}/branches

    // Branches
    // Update
    [HttpPut("users/{userId:guid}/branches")]
    [Authorize(Policy = ApiPolicies.UpdateSettings)]

    // 200 success
    [ProducesResponseType<ApiResponse<SetBranchResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserBranch)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<SetBranchResponse>>> UpdateUserBranch(
        [FromServices] ICommandHandler<SetBranchCommand, SetBranchResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetBranchBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetBranchCommand(
            userId,
            body.BranchId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetBranchResponse>(
            message: ApiMessages.UserBranchUpdated,
            time: dateTimeService,
            data: response));
    }

    // 1- Retrieve all departments:
    // GET api/admin/departments
    [HttpGet("departments")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // success 200
    [ProducesResponseType<ApiResponse<GetAllDepartmentsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllDepartments)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetAllDepartmentsResponse>>> GetAllDepartments(
        [FromServices] IQueryHandler<GetAllDepartmentsResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllDepartmentsResponse>(
            message: ApiMessages.DepartmentsRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 2- Retrieve user department:
    //    GET api/admin/users/{userId}/departments
    [HttpGet("users/{userId:guid}/departments")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetUserDepartmentResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserDepartment)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetUserDepartmentResponse>>> GetUserDepartment(
        [FromServices] IQueryHandler<GetUserDepartmentQuery, GetUserDepartmentResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(
            new GetUserDepartmentQuery(userId),
            cancellationToken);

        return Ok(new ApiResponse<GetUserDepartmentResponse>(
            message: ApiMessages.UserDepartmentRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 3- Update user department:
    // PUT api/admin/users/{userId}/departments
    [HttpPut("users/{userId:guid}/departments")]
    [Authorize(Policy = ApiPolicies.UpdateSettings)]

    // 200 success
    [ProducesResponseType<ApiResponse<SetDepartmentResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserDepartment)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<SetDepartmentResponse>>> UpdateUserDepartment(
        [FromServices] ICommandHandler<SetDepartmentCommand, SetDepartmentResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetDepartmentBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetDepartmentCommand(
            userId,
            body.DepartmentId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetDepartmentResponse>(
            message: ApiMessages.UserDepartmentUpdated,
            time: dateTimeService,
            data: response));
    }

    // 1- Retrieve all sectors:
    // GET api/admin/sectors
    [HttpGet("sectors")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // success 200
    [ProducesResponseType<ApiResponse<GetAllSectorsResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllSectors)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetAllSectorsResponse>>> GetAllSectors(
        [FromServices] IQueryHandler<GetAllSectorsResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllSectorsResponse>(
            message: ApiMessages.SectorsRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 2- Retrieve user sector:
    //    GET api/admin/users/{userId}/sectors
    [HttpGet("users/{userId:guid}/sectors")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // 200 success
    [ProducesResponseType<ApiResponse<GetUserSectorResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserSector)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetUserSectorResponse>>> GetUserSector(
        [FromServices] IQueryHandler<GetUserSectorQuery, GetUserSectorResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(
            new GetUserSectorQuery(userId),
            cancellationToken);

        return Ok(new ApiResponse<GetUserSectorResponse>(
            message: ApiMessages.UserSectorRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 3- Update user sector:
    // PUT api/admin/users/{userId}/sectors
    [HttpPut("users/{userId:guid}/sectors")]
    [Authorize(Policy = ApiPolicies.UpdateSettings)]
    [ProducesResponseType<ApiResponse<SetSectorResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserSector)]
    public async Task<ActionResult<ApiResponse<SetSectorResponse>>> UpdateUserSector(
        [FromServices] ICommandHandler<SetSectorCommand, SetSectorResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetSectorBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetSectorCommand(
            userId,
            body.SectorId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetSectorResponse>(
            message: ApiMessages.UserSectorUpdated,
            time: dateTimeService,
            data: response));
    }

    // 1- Retrieve all companies:
    // GET api/admin/companies
    [HttpGet("companies")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // success 200
    [ProducesResponseType<ApiResponse<GetAllCompaniesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllCompanies)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetAllCompaniesResponse>>> GetAllCompanies(
        [FromServices] IQueryHandler<GetAllCompaniesResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllCompaniesResponse>(
            message: ApiMessages.CompaniesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 2- Retrieve user companies:
    //    GET api/admin/users/{userId}/companies
    [HttpGet("users/{userId:guid}/companies")]
    [Authorize(Policy = ApiPolicies.GetSettings)]
    [ProducesResponseType<ApiResponse<GetAllCompaniesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserCompany)]

    // challenged 401
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status401Unauthorized,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status403Forbidden,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetAllCompaniesResponse>>> GetUserCompanies(
        [FromServices] IQueryHandler<GetUserCompanyQuery, GetAllCompaniesResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(
            new GetUserCompanyQuery(userId),
            cancellationToken);

        return Ok(new ApiResponse<GetAllCompaniesResponse>(
            message: ApiMessages.CompaniesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 3- Update user company:
    // PUT api/admin/users/{userId}/companies
    [HttpPut("{userId:guid}/companies")]
    [Authorize(Policy = ApiPolicies.UpdateSettings)]
    [ProducesResponseType<ApiResponse<SetCompanyResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserCompany)]

    // challenged 401
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status401Unauthorized,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status403Forbidden,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<SetCompanyResponse>>> UpdateUserCompany(
        [FromServices] ICommandHandler<SetCompanyCommand, SetCompanyResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetCompanyBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetCompanyCommand(
            userId,
            body.CompanyId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetCompanyResponse>(
            message: ApiMessages.UserCompanyUpdated,
            time: dateTimeService,
            data: response));
    }

    // 1- retrieve user ticket
    // GET api/admin/users/{userId}/tickets/{ticketId}
    [HttpGet("users/{userId:guid}/tickets/{ticketId:guid}")]
    [Authorize(Policy = "Permission:Settings.Get")]

    // 200 success
    [ProducesResponseType<ApiResponse<GetUserTicketPriorityResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetTicketPriority)]

    // challenged 401
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status401Unauthorized,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status403Forbidden,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetUserTicketPriorityResponse>>> GetTicketPriority(
        [FromServices] IQueryHandler<GetUserTicketPriorityQuery, GetUserTicketPriorityResponse> handler,
        [FromRoute] Guid userId,
        [FromRoute] Guid ticketId,
        CancellationToken cancellationToken)
    {
        var query = new GetUserTicketPriorityQuery(
            userId,
            ticketId);

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetUserTicketPriorityResponse>(
            message: ApiMessages.UserTicketRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 2- Retrieve all ticket priorities
    // GET api/admin/tickets/priorities
    [HttpGet("tickets/priorities")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // success 200
    [ProducesResponseType<ApiResponse<GetAllTicketPrioritiesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllTicketPriorities)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetAllTicketPrioritiesResponse>>> GetAllTicketPriorities(
        [FromServices] IQueryHandler<GetAllTicketPrioritiesResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllTicketPrioritiesResponse>(
            message: ApiMessages.TicketPrioritiesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 3- Update user ticket priority
    // PUT api/admin/users/{userId}/tickets/{ticketId}/priority
    [HttpPut("users/{userId:guid}/tickets/{ticketId:guid}/priority")]
    [Authorize(Policy = ApiPolicies.UpdateSettings)]

    // success 200
    [ProducesResponseType<ApiResponse<SetTicketPriorityResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateTicketPriority)]

    // challenged 401
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status401Unauthorized,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status403Forbidden,
    contentType: ApiContentTypes.ApplicationProblemJson)]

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

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetTicketPriorityResponse>(
            message: ApiMessages.TicketPriorityUpdated,
            time: dateTimeService,
            data: response));
    }

    // 4- retrieve all ticket statuses
    // GET api/admin/tickets/statuses
    [HttpGet("tickets/statuses")]
    [Authorize(Policy = ApiPolicies.GetSettings)]

    // success 200
    [ProducesResponseType<ApiResponse<GetAllTicketStatusesResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetAllTicketStatuses)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetAllTicketStatusesResponse>>> GetAllTicketStatuses(
        [FromServices] IQueryHandler<GetAllTicketStatusesResponse> handler,
        CancellationToken cancellationToken)
    {
        var response = await handler.HandleAsync(cancellationToken);

        return Ok(new ApiResponse<GetAllTicketStatusesResponse>(
            message: ApiMessages.TicketStatusesRetrieved,
            time: dateTimeService,
            data: response));
    }

    // 5- Update user ticket status
    // PUT api/admin/users/{userId}/tickets/{ticketId}/status
    [HttpPut("users/{userId:guid}/tickets/{ticketId:guid}/status")]
    [Authorize(Policy = ApiPolicies.UpdateSettings)]

    // 200 success
    [ProducesResponseType<ApiResponse<SetTicketStatusResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateTicketStatus)]

    // challenged 401
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status401Unauthorized,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status403Forbidden,
    contentType: ApiContentTypes.ApplicationProblemJson)]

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

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetTicketStatusResponse>(
            message: ApiMessages.TicketStatusUpdated,
            time: dateTimeService,
            data: response));
    }

    // GET api/admin/users/{userId}/status
    [HttpGet("users/{userId:guid}/status")]
    [Authorize(Policy = ApiPolicies.GetSettings)]
    [ProducesResponseType<ApiResponse<GetUserStatusResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetUserStatus)]

    // challenged 401
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status401Unauthorized,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
    type: typeof(ProblemDetails),
    statusCode: StatusCodes.Status403Forbidden,
    contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<GetUserStatusResponse>>> GetUserStatus(
        [FromServices] IQueryHandler<GetUserStatusQuery, GetUserStatusResponse> handler,
        [FromRoute] Guid userId,
        CancellationToken cancellationToken)
    {
        var query = new GetUserStatusQuery(userId);

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Ok(new ApiResponse<GetUserStatusResponse>(
            message: ApiMessages.UserStatusRetrieved,
            time: dateTimeService,
            data: response));
    }

    // PUT api/admin/users/{userId}/status
    [HttpPut("users/{userId:guid}/status")]
    [Authorize(Policy = ApiPolicies.UpdateSettings)]
    [ProducesResponseType<ApiResponse<SetUserStatusResponse>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.UpdateUserStatus)]

    // challenged 401
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status401Unauthorized,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    // forbidden 403
    [ProducesResponseType(
        type: typeof(ProblemDetails),
        statusCode: StatusCodes.Status403Forbidden,
        contentType: ApiContentTypes.ApplicationProblemJson)]

    public async Task<ActionResult<ApiResponse<SetUserStatusResponse>>> UpdateUserStatus(
        [FromServices] ICommandHandler<SetUserStatusCommand, SetUserStatusResponse> handler,
        [FromRoute] Guid userId,
        [FromBody] SetUserStatusBody body,
        CancellationToken cancellationToken)
    {
        var command = new SetUserStatusCommand(
            userId,
            body.StatusId);

        var response = await handler.HandleAsync(
            command,
            cancellationToken);

        return Ok(new ApiResponse<SetUserStatusResponse>(
            message: ApiMessages.UserStatusUpdated,
            time: dateTimeService,
            data: response));
    }
}
