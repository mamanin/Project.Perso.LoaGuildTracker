using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Extensions;
using WildGrowth.Providers;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get the <see cref="GuildSharedCode" /> of a <see cref="Guild" />.
/// </summary>
public class GetGuildSharedCodeQuery : IQuery<GuildSharedCodeResponse>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GetGuildSharedCodeQuery" />.
/// </summary>
public class GetGuildSharedCodeQueryValidator : AbstractValidator<GetGuildSharedCodeQuery>
{
    public GetGuildSharedCodeQueryValidator()
    {
        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEmpty();
    }
}

/// <summary>
///     Handler for the <see cref="GetGuildSharedCodeQuery" />.
/// </summary>
public class GetGuildSharedCodeQueryHandler : IQueryHandler<GetGuildSharedCodeQuery, GuildSharedCodeResponse>
{
    private readonly IGuildSharedCodeRepository _guildSharedCodeRepository;
    private readonly IMapperProvider _mapperProvider;

    public GetGuildSharedCodeQueryHandler(
        IGuildSharedCodeRepository guildSharedCodeRepository,
        IMapperProvider mapperProvider)
    {
        _guildSharedCodeRepository = guildSharedCodeRepository ?? throw new ArgumentNullException(nameof(guildSharedCodeRepository));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<GuildSharedCodeResponse> HandleAsync(GetGuildSharedCodeQuery query, CancellationToken cancellationToken = default)
    {
        var result = await _guildSharedCodeRepository.GetCodeAsync(query.GuildId, cancellationToken);

        if (result is null)
            throw new NotFoundException(nameof(GuildSharedCode), query.GuildId);

        return result
            .MapTo<GuildSharedCodeResponse>(_mapperProvider);
    }
}
