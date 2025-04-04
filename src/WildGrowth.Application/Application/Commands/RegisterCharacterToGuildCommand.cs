using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to register a character to a guild.
/// </summary>
public class RegisterCharacterToGuildCommand : InjectableObjectIdRequest, IRequest<Unit>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }

    [FromBody]
    public required RegisterCharacterToGuildRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterCharacterToGuildCommand" />.
/// </summary>
public class RegisterCharacterToGuildCommandValidator : AbstractValidator<RegisterCharacterToGuildCommand>
{
    public RegisterCharacterToGuildCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator,
        RegisterCharacterToGuildRequestValidator registerCharacterToGuildRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();

        RuleFor(x => x.Body)
            .SetValidator(registerCharacterToGuildRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="RegisterCharacterToGuildCommand" />.
/// </summary>
public class RegisterCharacterToGuildCommandHandler : IRequestHandler<RegisterCharacterToGuildCommand, Unit>
{
    private readonly IUserCharacterRelationRepository _userCharacterRelationRepository;
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;

    public RegisterCharacterToGuildCommandHandler(
        IUserCharacterRelationRepository userCharacterRelationRepository,
        IGuildCharacterRelationRepository guildCharacterRelationRepository)
    {
        _userCharacterRelationRepository = userCharacterRelationRepository ?? throw new ArgumentNullException(nameof(userCharacterRelationRepository));
        _guildCharacterRelationRepository = guildCharacterRelationRepository ?? throw new ArgumentNullException(nameof(guildCharacterRelationRepository));
    }

    /// <inheritdoc />
    public async Task<Unit> Handle(RegisterCharacterToGuildCommand request, CancellationToken cancellationToken = default)
    {
        var relation = await _userCharacterRelationRepository
            .GetAsync(request.UserId, request.Body.CharacterId, cancellationToken);

        if (relation is null)
            throw new ForbiddenException();
        
        // TODO: check <6 characters in guild

        _guildCharacterRelationRepository.Create(
            GuildCharacterRelation.Create(
                request.GuildId,
                request.Body.CharacterId,
                relation.CharacterName,
                request.UserId)
        );

        return Unit.Value;
    }
}
