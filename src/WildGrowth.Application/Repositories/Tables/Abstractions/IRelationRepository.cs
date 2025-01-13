namespace WildGrowth.Application.Repositories.Tables.Abstractions;

/// <summary>
///     Repository for checking agent relations.
/// </summary>
public interface IRelationRepository
{
    /// <summary>
    ///     Check if the user is an agent of the entity.
    /// </summary>
    /// <param name="partitionKey"></param>
    /// <param name="rowKey"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<bool> HasRelationAsync(Guid partitionKey, Guid rowKey, CancellationToken cancellationToken = default);
}
