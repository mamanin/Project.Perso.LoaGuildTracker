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
public class RegisterToGuildCommand : InjectableObjectIdRequest, IRequest<GuildResponse>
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
public class RegisterToGuildCommandHandler : IRequestHandler<RegisterToGuildCommand, GuildResponse>
{
    private readonly IGuildRepository _guildRepository;
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;

    public RegisterToGuildCommandHandler(
        IGuildRepository guildRepository,
        IUserGuildRelationRepository userGuildRelationRepository)
    {
        _guildRepository = guildRepository;
        _userGuildRelationRepository = userGuildRelationRepository;
    }

    /// <inheritdoc />
    public async Task<GuildResponse> Handle(RegisterToGuildCommand request, CancellationToken cancellationToken = default)
    {
        var result = await _guildRepository.GetAsync(request.Body.GuildId, cancellationToken);

        if (result is null)
            throw new NotFoundException(nameof(Guild), request.Body.GuildId);

        await _userGuildRelationRepository.CreateAsync(
            UserGuildRelation.Create(
                request.ObjectId!.Value,
                result.GuildId,
                result.Name),
            cancellationToken);

        return result;
    }
}
