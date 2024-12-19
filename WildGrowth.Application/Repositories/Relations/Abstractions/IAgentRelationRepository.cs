namespace WildGrowth.Application.Repositories.Relations.Abstractions;

/// <summary>
///     Repository for checking agent relations.
/// </summary>
public interface IAgentRelationRepository
{
    /// <summary>
    ///     Check if the user is an agent of the entity.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="targetId"></param>
    /// <returns></returns>
    public Task<bool> IsAgentAsync(Guid userId, Guid targetId);
}
