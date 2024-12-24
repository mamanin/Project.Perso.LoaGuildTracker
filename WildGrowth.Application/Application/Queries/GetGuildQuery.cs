using FluentValidation;
using WildGrowth.Application.Exceptions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Services;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get a quild
/// </summary>
public class GetGuildQuery : IQuery<GuildResponse>
{
    /// <summary>
    ///     The <see cref="Guild"/> id.
    /// </summary>
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GetGuildQuery"/>.
/// </summary>
public class GetGuildQueryValidator : AbstractValidator<GetGuildQuery>
{
    public GetGuildQueryValidator()
    {
        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEqual(Guid.Empty);
    }
}

/// <summary>
///     Handler for the <see cref="GetGuildQuery"/>.
/// </summary>
public class GetGuildQueryHandler : IQueryHandler<GetGuildQuery, GuildResponse>
{
    private readonly IGuildRepository _guildRepository;
    
    public GetGuildQueryHandler(IGuildRepository guildRepository)
    {
        _guildRepository = guildRepository;
    }

    /// <inheritdoc />
    public async Task<GuildResponse> HandleAsync(GetGuildQuery query, CancellationToken cancellationToken = default)
    {
        var result = await _guildRepository.GetAsync(query.GuildId, cancellationToken);
        
        return result ?? throw new NotFoundException(nameof(Guild), query.GuildId);
    }
}
