using System.Security.Claims;
using FluentValidation;
using WildGrowth.Core.Mediator;

namespace WildGrowth.Application.Models.Requests.Abstractions;

/// <summary>
///     Enable the <see cref="IQuery{TResult}"/> or the <see cref="IRequest{TResponse}"/> to be able to inject the user
///     id.
///     <see>
///         <cref>OidInjectorHandlerRouteHandlerBuilderExtensions.InjectObjectId</cref>
///     </see>
/// </summary>
public abstract class InjectableClaimRequest
{
    /// <summary>
    ///     The user id to inject from the <see cref="ClaimsPrincipal"/> present in the token.
    /// </summary>
    public string? SubClaim { get; private set; }

    /// <summary>
    ///     The user id of the current user.
    /// </summary>
    /// <exception cref="ArgumentNullException"></exception>
    public Guid UserId => Guid.Parse(SubClaim ?? throw new InvalidOperationException(nameof(@InjectableClaimRequest.SubClaim)));

    /// <summary>
    ///     The name of the user to inject from the <see cref="ClaimsPrincipal"/> present in the token.
    /// </summary>
    public string? NameClaim { get; private set; }

    /// <summary>
    ///     The pseudo of the current user.
    /// </summary>
    /// <exception cref="InvalidOperationException"></exception>
    public string Pseudo => NameClaim ?? throw new InvalidOperationException(nameof(@InjectableClaimRequest.NameClaim));

    /// <summary>
    ///     Indicates if the request should retrieve the pseudo of the user.
    /// </summary>
    public virtual bool RetrievePseudo => false;

    /// <summary>
    ///     Sets the claims for the request.
    /// </summary>
    /// <param name="subClaim"></param>
    /// <param name="nameClaim"></param>
    public void SetClaims(string subClaim, string? nameClaim = null)
    {
        SubClaim = subClaim;
        NameClaim = nameClaim;
    }
}

/// <summary>
///     Validator for the <see cref="InjectableClaimRequest"/>.
/// </summary>
public class InjectableClaimRequestValidator : AbstractValidator<InjectableClaimRequest>
{
    public InjectableClaimRequestValidator()
    {
        RuleFor(x => x.SubClaim)
            .Must(x => !string.IsNullOrWhiteSpace(x))
            .Must(x => Guid.TryParse(x, out _));

        When(
            x => x.RetrievePseudo,
            () =>
            {
                RuleFor(x => x.NameClaim)
                    .Must(x => !string.IsNullOrWhiteSpace(x));
            }
        );
    }
}
