namespace WildGrowth.Infrastructure.Infrastructure.Core;

/// <summary>
///     Result of a transaction operation in an execution strategy.
///     Without this type a generic parameter could not be checked for nullability.
/// </summary>
/// <typeparam name="T"></typeparam>
public class TransactionExecutionResult<T>
{
    public T? Value { get; set; }
}
