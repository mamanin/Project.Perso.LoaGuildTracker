using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get user characters in guild.
/// </summary>
public class GetUserCharactersByGuildQuery : InjectableObjectIdRequest, IQuery<Dictionary<Guid, string>>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GetUserCharactersByGuildQuery" />.
/// </summary>
public class GetUserCharactersByGuildQueryValidator : AbstractValidator<GetUserCharactersByGuildQuery>
{
    public GetUserCharactersByGuildQueryValidator(
        InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);

        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();
    }
}

/// <summary>
///     Handler for the <see cref="GetUserCharactersByGuildQuery" />.
/// </summary>
public class GetUserCharactersByGuildQueryHandler : IQueryHandler<GetUserCharactersByGuildQuery, Dictionary<Guid, string>>
{
    private readonly IGuildCharacterRelationRepository _guildCharacterRelationRepository;

    public GetUserCharactersByGuildQueryHandler(
        IGuildCharacterRelationRepository guildCharacterRelationRepository)
    {
        _guildCharacterRelationRepository = guildCharacterRelationRepository ?? throw new ArgumentNullException(nameof(guildCharacterRelationRepository));
    }

    public Task<Dictionary<Guid, string>> HandleAsync(GetUserCharactersByGuildQuery query, CancellationToken cancellationToken = default)
        => _guildCharacterRelationRepository
            .GetDictionaryByUserIdAsync(query.GuildId, query.UserId, cancellationToken);
}
