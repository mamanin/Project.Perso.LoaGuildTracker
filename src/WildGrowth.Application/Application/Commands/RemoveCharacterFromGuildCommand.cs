using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Repositories.Tables;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to remove a character from a guild.
/// </summary>
public class RemoveCharacterFromGuildCommand : InjectableObjectIdRequest, IRequest
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }

    [FromBody]
    public required RemoveCharacterFromGuildRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="RemoveCharacterFromGuildCommand" />.
/// </summary>
public class RemoveCharacterFromGuildCommandValidator : AbstractValidator<RemoveCharacterFromGuildCommand>
{
    public RemoveCharacterFromGuildCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator,
        RemoveCharacterFromGuildRequestValidator removeCharacterFromGuildRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.Body)
            .SetValidator(removeCharacterFromGuildRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="RemoveCharacterFromGuildCommand" />.
/// </summary>
public class RemoveCharacterFromGuildCommandHandler : IRequestHandler<RemoveCharacterFromGuildCommand>
{
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;

    public RemoveCharacterFromGuildCommandHandler(
        IGuildCharacterRelationRepository guildCharacterRelationRepository)
    {
        _guildCharacterRelationRepository = guildCharacterRelationRepository;
    }

    /// <inheritdoc />
    public Task Handle(RemoveCharacterFromGuildCommand request, CancellationToken cancellationToken = default)
        => _guildCharacterRelationRepository.RemoveAsync(
            request.GuildId,
            request.Body.CharacterId,
            cancellationToken);
}

