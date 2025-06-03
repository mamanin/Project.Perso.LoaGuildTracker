using FluentValidation;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WildGrowth.Application.Models.Requests.Abstractions;

/// <summary>
///     Enable the <see cref="IQuery{TResponse}" /> or the <see cref="IRequest{TResponse}" /> to be able to inject the user
///     id.
///     <see>
///         <cref>OidInjectorHandlerRouteHandlerBuilderExtensions.InjectObjectId</cref>
///     </see>
/// </summary>
public abstract class InjectableObjectIdRequest
{
    /// <summary>
    ///     The user id to inject.
    /// </summary>
    [BindNever]
    public Guid? ObjectId { get; set; }

    /// <summary>
    ///     The user id.
    /// </summary>
    /// <exception cref="ArgumentNullException"></exception>
    public Guid UserId
    {
        get => ObjectId ?? throw new ArgumentNullException(nameof(ObjectId));
    }
}

/// <summary>
///     Validator for the <see cref="InjectableObjectIdRequest" />.
/// </summary>
public class InjectableUserIdRequestValidator : AbstractValidator<InjectableObjectIdRequest>
{
    public InjectableUserIdRequestValidator()
    {
        RuleFor(x => x.ObjectId)
            .Must(x => x.HasValue)
            .Must(x => !string.IsNullOrWhiteSpace(x?.ToString()));
    }
}
