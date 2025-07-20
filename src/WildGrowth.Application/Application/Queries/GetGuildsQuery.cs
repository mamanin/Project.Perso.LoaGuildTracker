using FluentValidation;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Core.Mediator;
using WildGrowth.Repositories.Tables;

namespace WildGrowth.Application.Queries;

public class GetGuildsQuery : InjectableClaimRequest, IQuery<Dictionary<Guid, string>>;

/// <summary>
///     Validator for the <see cref="GetGuildsQuery"/>.
/// </summary>
public class GetGuildsQueryValidator : AbstractValidator<GetGuildsQuery>
{
    public GetGuildsQueryValidator(
        InjectableClaimRequestValidator injectableClaimRequestValidator)
    {
        RuleFor(x => x as InjectableClaimRequest)
            .SetValidator(injectableClaimRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="GetGuildsQuery"/>.
/// </summary>
public class GetGuildsQueryHandler : IQueryHandler<GetGuildsQuery, Dictionary<Guid, string>>
{
    private readonly IUserGuildRelationRepository _userGuildRelationRepository;

    public GetGuildsQueryHandler(IUserGuildRelationRepository userGuildRelationRepository)
    {
        _userGuildRelationRepository = userGuildRelationRepository ?? throw new ArgumentNullException(nameof(userGuildRelationRepository));
    }

    /// <inheritdoc />
    public Task<Dictionary<Guid, string>> HandleAsync(GetGuildsQuery query, CancellationToken cancellationToken = default)
        => _userGuildRelationRepository
            .GetDictionaryByUserIdAsync(query.UserId, cancellationToken);
}
