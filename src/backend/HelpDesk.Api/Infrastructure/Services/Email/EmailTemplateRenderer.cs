using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Services.Email;

public sealed class EmailTemplateRenderer(
    IStoragePathResolver storagePathResolver)
        : IEmailTemplateRenderer
{
    public async Task<string> RenderAsync(
        string templateName,
        Dictionary<string, string>? placeholders = null)
    {
        var templatePath = ResolveTemplatePath(
            storagePathResolver.EmailTemplatesDirectory,
            templateName);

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

    private static string ResolveTemplatePath(
        string templatesDirectory,
        string templateName)
    {
        if (string.IsNullOrWhiteSpace(templateName) ||
            !string.Equals(
                Path.GetFileName(templateName),
                templateName,
                StringComparison.Ordinal))
        {
            throw new ArgumentException(
                "Invalid email template name.",
                nameof(templateName));
        }

        var templatePath = Path.GetFullPath(
            Path.Combine(templatesDirectory, templateName));

        var directoryPath = Path.GetFullPath(templatesDirectory);

        if (!templatePath.StartsWith(
            directoryPath + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "Template path is outside the permitted directory.");
        }

        return templatePath;
    }
}
