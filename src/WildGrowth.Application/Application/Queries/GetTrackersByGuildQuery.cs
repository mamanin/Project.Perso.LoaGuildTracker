using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Application.Services;
using WildGrowth.Domain.Entities.Abstractions.Types;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get a guild tracker.
/// </summary>
public class GetTrackersByGuildQuery : IQuery<IEnumerable<UserTrackerResponse>>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GetTrackersByGuildQuery" />.
/// </summary>
public class GetTrackersByGuildQueryValidator : AbstractValidator<GetTrackersByGuildQuery>
{
    public GetTrackersByGuildQueryValidator()
    {
        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();
    }
}

/// <summary>
///     Handler for the <see cref="GetTrackersByGuildQuery" />.
/// </summary>
public class GetTrackersByGuildQueryHandler : IQueryHandler<GetTrackersByGuildQuery, IEnumerable<UserTrackerResponse>>
{
    private readonly ICharacterRepository _characterRepository;
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;

    public GetTrackersByGuildQueryHandler(
        IUserGuildRelationRepository userGuildRelationRepository,
        IGuildCharacterRelationRepository guildCharacterRelationRepository,
        ICharacterRepository characterRepository)
    {
        _userGuildRelationRepository = userGuildRelationRepository;
        _guildCharacterRelationRepository = guildCharacterRelationRepository;
        _characterRepository = characterRepository;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<UserTrackerResponse>> HandleAsync(GetTrackersByGuildQuery query, CancellationToken cancellationToken = default)
    {
        var usersTask = _userGuildRelationRepository
            .GetByGuildAsync(query.GuildId, cancellationToken);

        var charactersTask = _guildCharacterRelationRepository
            .GetByGuildIdAsync(query.GuildId, cancellationToken);

        await Task.WhenAll(usersTask, charactersTask);

        var users = await usersTask;
        var characters = await charactersTask;

        var charactersDetailsB = await _characterRepository
            .GetManyAsync<CharacterDetailsResponse>(
                characters.Select(x => $"{DocumentType.CharacterDocument}|{x.CharacterId}"),
                cancellationToken);

        return users
            .Select(user => UserTrackerResponse
                .Create(user, characters, charactersDetailsB));
    }
}
