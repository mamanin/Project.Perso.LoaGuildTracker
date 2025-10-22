using WildGrowth.Core.Mediator.Behaviors.Abstractions;

namespace WildGrowth.Core.Mediator.Configurations;

/// <summary>
///     Behavior configuration for the Mediator.
/// </summary>
public class BehaviorConfiguration
{
    /// <summary>
    ///     List of behavior types to be registered with the Mediator.
    /// </summary>
    public List<Type> BehaviorTypes { get; } = [];

    /// <summary>
    ///     Registers a <see cref="IPipelineBehavior{TRequest,TResult}"/> type with the Mediator.
    /// </summary>
    /// <param name="behaviorType"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <remarks>
    ///     ⚠️ When registering a behavior type, keep in mind that the behaviors will be executed in the order they are
    ///     registered. The first registered behavior will be executed first, followed by the second, and so on. ⚠️
    ///     This also means that the last registered behavior will be the first to execute its "after" logic.
    /// </remarks>
    public BehaviorConfiguration RegisterBehavior(Type behaviorType)
    {
        if (!behaviorType.IsGenericTypeDefinition && !behaviorType.IsSubclassOf(typeof(IPipelineBehavior<,>)))
        {
            throw new ArgumentException(
                $"The type '{behaviorType.Name}' type must be subclass of {nameof(IPipelineBehavior)} and a generic type definition.",
                nameof(behaviorType)
            );
        }

        BehaviorTypes.Add(behaviorType);
        return this;
    }
}
