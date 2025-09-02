using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get a quild.
/// </summary>
public class GetGuildQuery : InjectableClaimRequest, IQuery<GuildResponse>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GetGuildQuery"/>.
/// </summary>
public class GetGuildQueryValidator : AbstractValidator<GetGuildQuery>
{
    public GetGuildQueryValidator(InjectableClaimRequestValidator injectableClaimRequestValidator)
    {
        RuleFor(x => x as InjectableClaimRequest)
            .SetValidator(injectableClaimRequestValidator);

        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();
    }
}

/// <summary>
///     Handler for the <see cref="GetGuildQuery"/>.
/// </summary>
public class GetGuildQueryHandler : IQueryHandler<GetGuildQuery, GuildResponse>
{
    private readonly IGuildRepository _guildRepository;
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;

    public GetGuildQueryHandler(IGuildRepository guildRepository, IUserGuildRelationRepository userGuildRelationRepository)
    {
        _guildRepository = guildRepository ?? throw new ArgumentNullException(nameof(guildRepository));
        _userGuildRelationRepository = userGuildRelationRepository ?? throw new ArgumentNullException(nameof(userGuildRelationRepository));
    }

    /// <inheritdoc />
    public async Task<GuildResponse> HandleAsync(GetGuildQuery query, CancellationToken cancellationToken = default)
    {
        var guild = await _guildRepository
            .GetAsync<GuildResponse>(query.GuildId, cancellationToken);

        if (guild is null)
            throw new NotFoundException(nameof(Guild), query.GuildId);

        var userInGuild = await _userGuildRelationRepository
            .FindAsync(query.UserId, query.GuildId, cancellationToken);

        if (userInGuild is null)
            throw new NotFoundException(nameof(UserGuildRelation), $"UserId: {query.UserId}, GuildId: {query.GuildId}");

        guild.AggregateWithUserSettings(userInGuild);

        return guild;
    }
}
