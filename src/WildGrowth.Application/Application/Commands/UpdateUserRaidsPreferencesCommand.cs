using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Core.Mediator.Models;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to update the user raids preferences.
/// </summary>
public class UpdateUserRaidsPreferencesCommand : InjectableObjectIdRequest, ICommand<Unit>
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
public class UpdateUserRaidsPreferencesCommandHandler : ICommandHandler<UpdateUserRaidsPreferencesCommand, Unit>
{
    public Task<Unit> HandleAsync(UpdateUserRaidsPreferencesCommand command, CancellationToken cancellationToken)
        => throw new NotImplementedException();
}
