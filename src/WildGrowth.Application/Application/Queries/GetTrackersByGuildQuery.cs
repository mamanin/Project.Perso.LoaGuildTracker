using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Extensions;
using WildGrowth.Providers;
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
    private readonly IMapperProvider _mapperProvider;
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;

    public GetTrackersByGuildQueryHandler(
        IUserGuildRelationRepository userGuildRelationRepository,
        IGuildCharacterRelationRepository guildCharacterRelationRepository,
        ICharacterRepository characterRepository,
        IMapperProvider mapperProvider)
    {
        _userGuildRelationRepository = userGuildRelationRepository ?? throw new ArgumentNullException(nameof(userGuildRelationRepository));
        _guildCharacterRelationRepository = guildCharacterRelationRepository ?? throw new ArgumentNullException(nameof(guildCharacterRelationRepository));
        _characterRepository = characterRepository ?? throw new ArgumentNullException(nameof(characterRepository));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<UserTrackerResponse>> HandleAsync(GetTrackersByGuildQuery query, CancellationToken cancellationToken = default)
    {
        var usersRelationTask = _userGuildRelationRepository
            .GetByGuildAsync(query.GuildId, cancellationToken);

        var charactersRelationTask = _guildCharacterRelationRepository
            .GetByGuildIdAsync(query.GuildId, cancellationToken);

        await Task.WhenAll(usersRelationTask, charactersRelationTask);

        var usersRelation = await usersRelationTask;
        var charactersRelation = await charactersRelationTask;

        var charactersDetails = await _characterRepository.GetManyAsync<CharacterDetailsResponse>(
            charactersRelation.Select(x => x.CharacterId),
            cancellationToken
        );

        return usersRelation.Select(user => user
            .MapTo<UserTrackerResponse>(_mapperProvider)
            .RegisterCharacters(charactersRelation, charactersDetails)
        );
    }
}
