using WildGrowth.Domain.Events.Abstractions;

namespace WildGrowth.Application.Contexts;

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
    public void RegisterEvents<T>(T entity);
}
