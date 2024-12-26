using FluentValidation;
using MediatR;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Commands;

/// <summary>
///     Command to create a guild.
/// </summary>
public class CreateGuildCommand : InjectableObjectIdRequest, IRequest<GuildResponse>
{
    public required CreateGuildRequest Guild { get; set; }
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

        RuleFor(x => x.Guild)
            .SetValidator(guildValidator);
    }
}

/// <summary>
///     Handler for the <see cref="CreateGuildCommand" />.
/// </summary>
public class CreateGuildCommandHandler : IRequestHandler<CreateGuildCommand, GuildResponse>
{
    private readonly IGuildRepository _guildRepository;

    public CreateGuildCommandHandler(IGuildRepository guildRepository)
    {
        _guildRepository = guildRepository;
    }

    /// <inheritdoc />
    public Task<GuildResponse> Handle(CreateGuildCommand request, CancellationToken cancellationToken = default)
        => _guildRepository.CreateAsync(
            Guild.Create(
                request.ObjectId!.Value,
                request.Guild.Name),
            cancellationToken);
}
