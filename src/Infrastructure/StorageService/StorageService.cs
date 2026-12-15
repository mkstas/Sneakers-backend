using Application.Abstractions.StorageService;

namespace StorageService;

/// <summary>
/// <see cref="IStorageService"/> implementation.
/// </summary>
internal sealed class StorageService : IStorageService
{
    /// <inheritdoc />
    public async Task<string> SaveAsync(Stream content, string fileName, string folder, CancellationToken cancellationToken = default)
    {
        var fileExtensions = Path.GetExtension(fileName);
        var newFileName = $"{Guid.CreateVersion7()}{fileExtensions}";

        var baseDirectory = Path.GetFullPath("static");
        var targetDirectory = Path.GetFullPath(Path.Combine(baseDirectory, folder));

        if (!Directory.Exists(targetDirectory))
            Directory.CreateDirectory(targetDirectory);

        var filePath = Path.Combine(targetDirectory, newFileName);

        await using var fileStream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await content.CopyToAsync(fileStream, cancellationToken);

        return $"/{folder}/{newFileName}";
    }

    /// <inheritdoc />
    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        var baseDirectory = Path.GetFullPath("static");
        var filePath = Path.Combine(baseDirectory, path);

        if (File.Exists(filePath))
            File.Delete(filePath);

        return Task.CompletedTask;
    }
}
