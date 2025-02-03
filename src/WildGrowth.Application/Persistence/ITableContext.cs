using Azure.Data.Tables;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Persistence;

/// <summary>
///     Interface to define table specific behaviors.
/// </summary>
public interface ITableContext
{
    /// <summary>
    ///     Register <see cref="DomainEvent"/> for a specific entity.
    /// </summary>
    /// <param name="entity"></param>
    /// <typeparam name="T"></typeparam>
    public void RegisterEvents<T>(T entity) where T : DomainEntity, ITableEntity;
    
    /// <summary>
    ///     Register <see cref="DomainEvent"/> for a collection of entities.
    /// </summary>
    /// <param name="entities"></param>
    /// <typeparam name="T"></typeparam>
    public void RegisterEvents<T>(IEnumerable<T> entities) where T : DomainEntity, ITableEntity;
}
