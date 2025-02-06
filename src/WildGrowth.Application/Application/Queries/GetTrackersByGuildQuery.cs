using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Queries;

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
        _userGuildRelationRepository = userGuildRelationRepository ?? throw new ArgumentNullException(nameof(userGuildRelationRepository));
        _guildCharacterRelationRepository = guildCharacterRelationRepository ?? throw new ArgumentNullException(nameof(guildCharacterRelationRepository));
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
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

        var charactersDetails = await _characterRepository
            .GetManyAsync<CharacterDetailsResponse>(
                characters.Select(x => $"{DocumentType.CharacterDocument}|{x.CharacterId}"),
                cancellationToken);

        return users
            .Select(user => UserTrackerResponse
                .Create(user, characters, charactersDetails));
    }
}
