using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to register to a guild.
/// </summary>
public class RegisterToGuildCommand : InjectableObjectIdRequest, IRequest<KeyValuePair<Guid, string>>
{
    [FromBody]
    public required RegisterToGuildRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="RegisterToGuildCommand" />.
/// </summary>
public class RegisterToGuildCommandValidator : AbstractValidator<RegisterToGuildCommand>
{
    public RegisterToGuildCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator,
        RegisterToGuildRequestValidator registerToGuildRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.Body)
            .SetValidator(registerToGuildRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="RegisterToGuildCommand" />.
/// </summary>
public class RegisterToGuildCommandHandler : IRequestHandler<RegisterToGuildCommand, KeyValuePair<Guid, string>>
{
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;

    public RegisterToGuildCommandHandler(
        IGuildSharedCodeRepository guildSharedCodeRepository,
        IUserRepository userRepository,
        IUserGuildRelationRepository userGuildRelationRepository)
    {
        _guildSharedCodeRepository = guildSharedCodeRepository;
        _userRepository = userRepository;
        _userGuildRelationRepository = userGuildRelationRepository;
    }

    /// <inheritdoc />
    public async Task<KeyValuePair<Guid, string>> Handle(RegisterToGuildCommand request, CancellationToken cancellationToken = default)
    {
        var guild = await _guildSharedCodeRepository.GetByCodeAsync(request.Body.Code, cancellationToken);

        if (guild is null)
            throw new NotFoundException($"Unable to find a {nameof(Guild)} with the code {request.Body.Code}");
        
        var user = await _userRepository.GetAsync(request.ObjectId!.Value, cancellationToken);

        if (user is null)
            throw new NotFoundException(nameof(User), request.ObjectId.Value);

        await _userGuildRelationRepository.CreateAsync(
            UserGuildRelation.Create(
                user.UserId,
                guild.GuildId,
                user.Pseudo,
                guild.GuildName,
                0),
            cancellationToken);

        return KeyValuePair
            .Create(guild.GuildId, guild.GuildName);
    }
}
