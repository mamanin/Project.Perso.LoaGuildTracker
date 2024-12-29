using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to register a character to a guild.
/// </summary>
public class RegisterCharacterToGuildCommand : InjectableObjectIdRequest, IRequest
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
            .NotEqual(Guid.Empty);

        RuleFor(x => x.Body)
            .SetValidator(registerCharacterToGuildRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="RegisterCharacterToGuildCommand" />.
/// </summary>
public class RegisterCharacterToGuildCommandHandler : IRequestHandler<RegisterCharacterToGuildCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserCharacterRelationRepository _userCharacterRelationRepository;
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;

    public RegisterCharacterToGuildCommandHandler(
        IUserRepository userRepository,
        IUserCharacterRelationRepository userCharacterRelationRepository,
        IGuildCharacterRelationRepository guildCharacterRelationRepository)
    {
        _userRepository = userRepository;
        _userCharacterRelationRepository = userCharacterRelationRepository;
        _guildCharacterRelationRepository = guildCharacterRelationRepository;
    }

    /// <inheritdoc />
    public async Task Handle(RegisterCharacterToGuildCommand request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetAsync(request.ObjectId!.Value, cancellationToken);

        var relation = await _userCharacterRelationRepository.GetAsync(user.UserId, request.Body.CharacterId, cancellationToken);

        if (relation is null)
            throw new ForbiddenException();

        await _guildCharacterRelationRepository.CreateAsync(
            GuildCharacterRelation.Create(
                request.GuildId,
                request.Body.CharacterId,
                relation.CharacterName,
                user.UserId,
                user.Pseudo,
                0),
            cancellationToken);
    }
}
