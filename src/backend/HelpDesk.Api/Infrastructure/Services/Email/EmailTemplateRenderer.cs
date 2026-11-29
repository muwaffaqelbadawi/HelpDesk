using HelpDesk.Shared.Interfaces;
using Microsoft.Extensions.Options;

namespace HelpDesk.Infrastructure.Services.Email;

public sealed class EmailTemplateRenderer(
    IWebHostEnvironment environment,
    IOptions<EmailTemplateOptions> options)
        : IEmailTemplateRenderer
{
    public async Task<string> RenderAsync(
        string templateName,
        Dictionary<string, string>? placeholders = null)
    {
        var templatePath = Path.GetFullPath(
           Path.Combine(
               environment.ContentRootPath,
               options.Value.TemplatePath,
               templateName));

        var template = await File.ReadAllTextAsync(templatePath);

        if (placeholders is null)
            return template;

        foreach (var (key, value) in placeholders)
        {
            template = template.Replace(
                $"{{{key}}}",
                value);
        }

        return template;
    }
}
