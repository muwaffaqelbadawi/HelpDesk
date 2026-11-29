using HelpDesk.Infrastructure.Services.Email.TestEmail;
using HelpDesk.Shared.Interfaces;
using HelpDesk.Shared.Responses;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Presentation.Controllers.TestEmail;

[ApiController]
[Route("api/test-email")]
public sealed class TestEmailController : ControllerBase
{
    // Test email controller

    [HttpPost]
    [ProducesResponseType(
        statusCode: StatusCodes.Status204NoContent,
        Description = ApiEndpointsDescriptions.TestEmail)]
    public async Task<IActionResult> SendEmail(
        [FromServices] ICommandHandler<TestEmailCommand> handler,
        [FromBody] TestEmailBody body,
        CancellationToken cancellationToken)
    {
        var command = new TestEmailCommand(body.RecipientEmail);

        await handler.HandleAsync(
            command,
            cancellationToken);

        return NoContent();
    }
}
