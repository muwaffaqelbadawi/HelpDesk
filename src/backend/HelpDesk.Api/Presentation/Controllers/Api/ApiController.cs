using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.Api;

[ApiController]
[Route("/")]
public sealed class ApiController(IDateTimeService dateTimeService) : ControllerBase
{
    // Api info

    [HttpGet]
    [ProducesResponseType<ApiResponse<ApiResponse<ApiInfo>>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetApiInfo)]
    public IActionResult GetApiInfo()
    {
        return Ok(new ApiResponse<ApiInfo>(
            message: ApiMessages.ApiInfo,
            time: dateTimeService,
            data: new ApiInfo
            {
                Name = "HelpDesk API",
                Version = "1.0.0",
                Status = "Running"
            }));
    }

    // API health

    [HttpGet("health")]
    [ProducesResponseType<ApiResponse<ApiResponse<ApiHealth>>>(
        statusCode: StatusCodes.Status200OK,
        contentType: ApiContentTypes.ApplicationJson,
        Description = ApiEndpointsDescriptions.GetApiHealth)]
    public IActionResult GetHealth()
    {
        return Ok(new ApiResponse<ApiHealth>(
            message: ApiMessages.ApiHealthy,
            time: dateTimeService,
            data: new ApiHealth
            {
                Status = "Healthy"
            }));
    }
}
