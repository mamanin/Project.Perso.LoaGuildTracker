using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Core.Mediator.Models;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to update the user characters preferences.
/// </summary>
public class UpdateUserCharactersPreferencesCommand : InjectableObjectIdRequest, ICommand<Unit>
{
    [FromBody]
    public required UpdateCharactersPreferencesRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateUserCharactersPreferencesCommand" />.
/// </summary>
public class UpdateUserCharactersPreferencesCommandValidator : AbstractValidator<UpdateUserCharactersPreferencesCommand>
{
    public UpdateUserCharactersPreferencesCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="UpdateUserCharactersPreferencesCommand" />.
/// </summary>
public class UpdateUserCharactersPreferencesCommandHandler : ICommandHandler<UpdateUserCharactersPreferencesCommand, Unit>
{
    public Task<Unit> HandleAsync(UpdateUserCharactersPreferencesCommand command, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
