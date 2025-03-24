using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to create a guild.
/// </summary>
public class CreateGuildCommand : InjectableObjectIdRequest, IRequest<GuildResponse>
{
    [FromBody]
    public required CreateGuildRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="CreateGuildCommand" />.
/// </summary>
public class CreateGuildCommandValidator : AbstractValidator<CreateGuildCommand>
{
    public CreateGuildCommandValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator,
        CreateGuildRequestValidator guildValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.Body)
            .SetValidator(guildValidator);
    }
}

/// <summary>
///     Handler for the <see cref="CreateGuildCommand" />.
/// </summary>
public class CreateGuildCommandHandler : IRequestHandler<CreateGuildCommand, GuildResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IGuildRepository _guildRepository;

    public CreateGuildCommandHandler(IUserRepository userRepository, IGuildRepository guildRepository)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _guildRepository = guildRepository ?? throw new ArgumentNullException(nameof(guildRepository));
    }

    /// <inheritdoc />
    public async Task<GuildResponse> Handle(CreateGuildCommand request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository
            .GetAsync(request.ObjectId!.Value, cancellationToken);

        if (user is null)
            throw new NotFoundException(nameof(User), request.ObjectId.Value);

        return await _guildRepository.CreateAsync(
            Guild.Create(
                user.Id,
                user.Pseudo,
                request.Body.Name),
            cancellationToken
        );
    }
}
