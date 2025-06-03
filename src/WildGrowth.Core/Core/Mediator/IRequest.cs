namespace WildGrowth.Core.Mediator;

/// <summary>
///     Represents a request that can be handled by the mediator.
/// </summary>
/// <remarks>
///     Use this interface for configuring the mediator to handle requests.
///     To implement a request, use the <see cref="IQuery{TResult}" /> and <see cref="ICommand{TResult}" /> interfaces.
/// </remarks>
public interface IRequest;
