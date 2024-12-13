namespace WildGrowth.Infrastructure.Application;

/// <summary>
///     Interface to define system specific behaviors on DbContext.
/// </summary>
public interface ISystemContext
{
    /// <summary>
    ///     Save changes directly without any event handling.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<int> SaveChangesDirectAsync(CancellationToken cancellationToken = default);
}
