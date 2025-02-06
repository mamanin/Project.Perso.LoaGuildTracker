using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to remove a character from a guild.
/// </summary>
public class RemoveCharacterFromGuildCommand : InjectableObjectIdRequest, IRequest<Unit>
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
public class RemoveCharacterFromGuildCommandHandler : IRequestHandler<RemoveCharacterFromGuildCommand, Unit>
{
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;

    public RemoveCharacterFromGuildCommandHandler(
        IGuildCharacterRelationRepository guildCharacterRelationRepository)
    {
        _guildCharacterRelationRepository = guildCharacterRelationRepository ?? throw new ArgumentNullException(nameof(guildCharacterRelationRepository));
    }

    /// <inheritdoc />
    public async Task<Unit> Handle(RemoveCharacterFromGuildCommand request, CancellationToken cancellationToken = default)
    {
        var relation = await _guildCharacterRelationRepository.GetAsync(request.GuildId, request.CharacterId, cancellationToken);

        if (relation is null)
            return Unit.Value;

        await _guildCharacterRelationRepository.RemoveAsync(
            relation.Delete(),
            cancellationToken
        );

        return Unit.Value;
    }
}
