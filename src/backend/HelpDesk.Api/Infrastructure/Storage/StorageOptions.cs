using HelpDesk.Infrastructure.Services.DataIngestion.Importing.Options;
using HelpDesk.Infrastructure.Services.Email;
using HelpDesk.Infrastructure.Services.ExternalStorage;

namespace HelpDesk.Infrastructure.Storage;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string RootPath { get; set; } = null!;

    public DataImportStorageOptions DataImport { get; set; } = new();

    public AttachmentStorageOptions Attachments { get; set; } = new();

    public EmailTemplateStorageOptions EmailTemplates { get; set; } = new();
}
