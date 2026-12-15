namespace Application.Abstractions.StorageService;

/// <summary>
/// Provides file storage operations.
/// </summary>
public interface IStorageService
{
    /// <summary>
    /// Saves a data stream to storage.
    /// </summary>
    /// <param name="content">The stream containing the file content.</param>
    /// <param name="fileName">The name of the file to save.</param>
    /// <param name="folder">The target folder in storage.</param>
    /// <returns>The path of the saved file.</returns>
    Task<string> SaveAsync(Stream content, string fileName, string folder, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a file from storage at the specified path.
    /// </summary>
    /// <param name="path">The path of the file to delete.</param>
    /// <returns>A task that represents the asynchronous delete operation.</returns>
    Task DeleteAsync(string path, CancellationToken cancellationToken = default);
}
