using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to update the user raids preferences.
/// </summary>
public class UpdateUserRaidsPreferencesCommand : InjectableObjectIdRequest, IRequest<Unit>
{
    [FromBody]
    public required UpdateRaidsPreferencesRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateUserRaidsPreferencesCommand" />.
/// </summary>
public class UpdateUserRaidsPreferencesCommandValidator : AbstractValidator<UpdateUserRaidsPreferencesCommand>
{
    public UpdateUserRaidsPreferencesCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="UpdateUserRaidsPreferencesCommand" />.
/// </summary>
public class UpdateUserRaidsPreferencesCommandHandler : IRequestHandler<UpdateUserRaidsPreferencesCommand, Unit>
{
    public Task<Unit> Handle(UpdateUserRaidsPreferencesCommand request, CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
