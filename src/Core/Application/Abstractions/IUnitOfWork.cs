namespace Application.Abstractions;

/// <summary>
/// Coordinates saving changes within a single write operation.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Commits pending changes atomically.
    /// </summary>
    /// <returns>Number of affected state entries.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
