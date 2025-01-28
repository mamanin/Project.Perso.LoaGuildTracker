using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Application.Mappers;
using WildGrowth.Application.Application.Models.Exceptions;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Domain.Domain.Entities.AppData;
using WildGrowth.Domain.Domain.Entities.Tables;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get the <see cref="GuildSharedCode"/> of a <see cref="Guild"/>.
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

    public GetGuildSharedCodeQueryHandler(IGuildSharedCodeRepository guildSharedCodeRepository)
    {
        _guildSharedCodeRepository = guildSharedCodeRepository;
    }

    /// <inheritdoc />
    public async Task<GuildSharedCodeResponse> HandleAsync(GetGuildSharedCodeQuery query, CancellationToken cancellationToken)
    {
        var result = await _guildSharedCodeRepository.GetCodeAsync(query.GuildId, cancellationToken);
        
        if (result is null)
            throw new NotFoundException(nameof(GuildSharedCode), query.GuildId);

        return result
            .MapTo<GuildSharedCodeResponse>();
    }
}
