using HelpDesk.Infrastructure.Extensions;
using HelpDesk.Infrastructure.Services.Email;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace HelpDesk.Tests.Unit.Infrastructure.Services;

public sealed class EmailTemplateOptionsTests
{
    [Fact]
    public void Should_bind_email_template_path()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["Email:TemplatePath"] = "templates/email";

        builder.AddEmail();

        using var provider = builder.Services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<EmailTemplateOptions>>().Value;

        Assert.Equal("templates/email", options.TemplatePath);
    }
}
