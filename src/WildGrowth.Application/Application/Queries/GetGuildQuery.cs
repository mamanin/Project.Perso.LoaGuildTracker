using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get a quild.
/// </summary>
public class GetGuildQuery : IQuery<GuildResponse>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GetGuildQuery" />.
/// </summary>
public class GetGuildQueryValidator : AbstractValidator<GetGuildQuery>
{
    public GetGuildQueryValidator()
    {
        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();
    }
}

/// <summary>
///     Handler for the <see cref="GetGuildQuery" />.
/// </summary>
public class GetGuildQueryHandler : IQueryHandler<GetGuildQuery, GuildResponse>
{
    private readonly IGuildRepository _guildRepository;

    public GetGuildQueryHandler(IGuildRepository guildRepository)
    {
        _guildRepository = guildRepository ?? throw new ArgumentNullException(nameof(guildRepository));
    }

    /// <inheritdoc />
    public async Task<GuildResponse> HandleAsync(GetGuildQuery query, CancellationToken cancellationToken = default)
    {
        var result = await _guildRepository
            .GetAsync<GuildResponse>(query.GuildId, cancellationToken);

        return result ?? throw new NotFoundException(nameof(Guild), query.GuildId);
    }
}
