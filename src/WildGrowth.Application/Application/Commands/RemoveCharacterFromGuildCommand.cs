using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to remove a character from a guild.
/// </summary>
public class RemoveCharacterFromGuildCommand : InjectableObjectIdRequest, ICommand<Unit>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }

    [FromRoute(Name = nameof(CharacterId))]
    public required Guid CharacterId { get; init; }
}

/// <summary>
///     Validator for the <see cref="RemoveCharacterFromGuildCommand" />.
/// </summary>
public class RemoveCharacterFromGuildCommandValidator : AbstractValidator<RemoveCharacterFromGuildCommand>
{
    public RemoveCharacterFromGuildCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.CharacterId)
            .NotNull()
            .NotEmpty();
    }
}

/// <summary>
///     Handler for the <see cref="RemoveCharacterFromGuildCommand" />.
/// </summary>
public class RemoveCharacterFromGuildCommandHandler : ICommandHandler<RemoveCharacterFromGuildCommand, Unit>
{
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;

    public RemoveCharacterFromGuildCommandHandler(
        IGuildCharacterRelationRepository guildCharacterRelationRepository)
    {
        _guildCharacterRelationRepository = guildCharacterRelationRepository ?? throw new ArgumentNullException(nameof(guildCharacterRelationRepository));
    }

    /// <inheritdoc />
    public async Task<Unit> HandleAsync(RemoveCharacterFromGuildCommand command, CancellationToken cancellationToken = default)
    {
        var relation = await _guildCharacterRelationRepository
            .GetAsync(command.GuildId, command.CharacterId, cancellationToken);

        if (relation is null)
            return Unit.Value;

        _guildCharacterRelationRepository.Remove(relation.Delete());

        return Unit.Value;
    }
}
