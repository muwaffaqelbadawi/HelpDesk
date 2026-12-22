using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Services.Email;

public sealed class EmailTemplateRenderer(IStoragePathResolver storagePathResolver)
	: IEmailTemplateRenderer
{
	public async Task<string> RenderAsync(
		string templateName,
		Dictionary<string, string>? placeholders = null)
	{
		var templatePath = storagePathResolver.EmailTemplatesDirectory;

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
