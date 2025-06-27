using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.AppData.Objects;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to update user raid preferences.
/// </summary>
public class UpdateUserRaidPreferencesCommand : InjectableObjectIdRequest, IEntityAuditTrailCommand<Unit>
{
    /// <inheritdoc />
    public string EntityType => nameof(User);

    /// <inheritdoc />
    public Guid EntityId => UserId;

    [FromBody]
    public required UpdateUserRaidPreferencesRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="UpdateUserRaidPreferencesCommand"/>.
/// </summary>
public class UpdateUserRaidPreferencesCommandValidator : AbstractValidator<UpdateUserRaidPreferencesCommand>
{
    public UpdateUserRaidPreferencesCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator,
        UpdateUserRaidPreferencesRequestValidator updateUserRaidPreferencesRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.Body)
            .SetValidator(updateUserRaidPreferencesRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="UpdateUserRaidPreferencesCommand"/>.
/// </summary>
public class UpdateUserRaidPreferencesCommandHandler : ICommandHandler<UpdateUserRaidPreferencesCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapperProvider _mapperProvider;

    public UpdateUserRaidPreferencesCommandHandler(IUserRepository userRepository, IMapperProvider mapperProvider)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<Unit> HandleAsync(UpdateUserRaidPreferencesCommand command, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetEntityAsync(command.EntityId, cancellationToken);

        if (user is null)
            throw new NotFoundException(nameof(User), command.UserId);

        user.UpdatePreferences(
            command.Body.MapTo<RaidPreference>(_mapperProvider)
        );
        
        return Unit.Value;
    }
}
