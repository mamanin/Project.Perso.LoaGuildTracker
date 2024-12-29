using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Services;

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
///     Validator for the <see cref="GetTrackersByGuildQuery"/>.
/// </summary>
public class GetTrackersByGuildQueryValidator : AbstractValidator<GetTrackersByGuildQuery>
{
    public GetTrackersByGuildQueryValidator()
    {
        RuleFor(x => x.GuildId)
            .NotNull()
            .NotEqual(Guid.Empty);
    }
}

/// <summary>
///     Handler for the <see cref="GetTrackersByGuildQuery"/>.
/// </summary>
public class GetTrackersByGuildQueryHandler : IQueryHandler<GetTrackersByGuildQuery, IEnumerable<UserTrackerResponse>>
{
    public GetTrackersByGuildQueryHandler()
    {
    }

    /// <inheritdoc />
    public async Task<IEnumerable<UserTrackerResponse>> HandleAsync(GetTrackersByGuildQuery query, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
