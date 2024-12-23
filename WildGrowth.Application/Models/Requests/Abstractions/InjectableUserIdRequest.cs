using FluentValidation;
using MediatR;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Models.Requests.Abstractions;

/// <summary>
///     Enable the <see cref="IQuery{TResponse}"/> or the <see cref="IRequest{TResponse}"/> to be able to inject the user id.
///     <see>
///         <cref>OidInjectorHandlerRouteHandlerBuilderExtensions.InjectOid</cref>
///     </see>
/// </summary>
public abstract class InjectableUserIdRequest
{
    /// <summary>
    ///     The user id to inject.
    /// </summary>
    public Guid? UserId { get; set; }
}

/// <summary>
///     Validator for the <see cref="InjectableUserIdRequest"/>.
/// </summary>
public class InjectableUserIdRequestValidator : AbstractValidator<InjectableUserIdRequest>
{
    public InjectableUserIdRequestValidator()
    {
        RuleFor(x => x.UserId.HasValue)
            .Equal(true);

        RuleFor(x => x.UserId!.Value)
            .NotEqual(Guid.Empty);
    }
}
