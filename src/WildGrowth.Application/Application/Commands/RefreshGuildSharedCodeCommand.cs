using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Commands;

// TODO: endpoint
/// <summary>
///     Refresh the current <see cref="Guild"/> <see cref="GuildSharedCode.SharedCode"/>
/// </summary>
public class RefreshGuildSharedCodeCommand : ICommand<Unit>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="RefreshGuildSharedCodeCommand"/>.
/// </summary>
public class RefreshGuildSharedCodeCommandValidator : AbstractValidator<RefreshGuildSharedCodeCommand>
{
    public RefreshGuildSharedCodeCommandValidator()
    {
        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();
    }
}

/// <summary>
///     Handler for the <see cref="RefreshGuildSharedCodeCommand"/>.
/// </summary>
public class RefreshGuildSharedCodeCommandHandler : ICommandHandler<RefreshGuildSharedCodeCommand, Unit>
{
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;

    public RefreshGuildSharedCodeCommandHandler(IGuildSharedCodeRepository guildSharedCodeRepository)
    {
        _guildSharedCodeRepository = guildSharedCodeRepository ?? throw new ArgumentNullException(nameof(guildSharedCodeRepository));
    }

    public async Task<Unit> HandleAsync(RefreshGuildSharedCodeCommand command, CancellationToken cancellationToken = default)
    {
        var sharedCodes = await _guildSharedCodeRepository
            .ListAsync(command.GuildId, cancellationToken);

        if (sharedCodes.Length is not 0)
            _guildSharedCodeRepository.RemoveMany(sharedCodes);

        _guildSharedCodeRepository.Create(
            GuildSharedCode.Create(command.GuildId)
        );

        return Unit.Value;
    }
}
