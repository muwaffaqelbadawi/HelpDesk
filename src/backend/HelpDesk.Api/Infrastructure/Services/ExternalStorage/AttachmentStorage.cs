using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Services.ExternalStorage;

public sealed class AttachmentStorage : IAttachmentStorage
{
	private readonly string _rootPath;

	public AttachmentStorage(IStoragePathResolver storagePathResolver)
	{
		_rootPath = storagePathResolver.AttachmentsDirectory;

		Directory.CreateDirectory(_rootPath);
	}

	public async Task<string> UploadAsync(
		Guid attachmentId,
		Stream file,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(file);

		var storageKey = attachmentId.ToString();
		var filePath = GetFilePath(storageKey);
		var fileCreated = false;

		try
		{
			await using var destination = new FileStream(
				filePath,
				FileMode.CreateNew,
				FileAccess.Write,
				FileShare.None,
				bufferSize: 81920,
				useAsync: true);

			fileCreated = true;

			await file.CopyToAsync(
				destination,
				cancellationToken);

			return storageKey;
		}
		catch
		{
			if (fileCreated)
			{
				try
				{
					File.Delete(filePath);
				}
				catch
				{
					// Log cleanup failure if a logger is available.
				}
			}

			throw;
		}
	}

	public Task DeleteAsync(
		string storageKey,
		CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		var filePath = GetFilePath(storageKey);

		File.Delete(filePath);

		return Task.CompletedTask;
	}

	public Task<Stream> OpenReadAsync(
		string storageKey,
		CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();

		var filePath = GetFilePath(storageKey);

		if (!File.Exists(filePath))
		{
			throw new FileNotFoundException(
				"The requested attachment was not found.",
				storageKey);
		}

		Stream content = new FileStream(
			filePath,
			FileMode.Open,
			FileAccess.Read,
			FileShare.Read,
			bufferSize: 81920,
			options: FileOptions.Asynchronous | FileOptions.SequentialScan);

		return Task.FromResult(content);
	}

	private string GetFilePath(string storageKey)
	{
		if (!Guid.TryParseExact(storageKey, "D", out _))
		{
			throw new ArgumentException(
				"Invalid attachment storage key.",
				nameof(storageKey));
		}

		return Path.Combine(_rootPath, storageKey);
	}
}
