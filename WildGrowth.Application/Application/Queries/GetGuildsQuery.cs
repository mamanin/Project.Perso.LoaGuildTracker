using FluentValidation;
using WildGrowth.Application.Exceptions;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Application.Queries;

public class GetGuildsQuery : InjectableObjectIdRequest, IQuery<Dictionary<Guid, string>>;

/// <summary>
///     Validator for the <see cref="GetGuildsQuery"/>.
/// </summary>
public class GetGuildsQueryValidator : AbstractValidator<GetGuildsQuery>
{
    public GetGuildsQueryValidator(InjectableUserIdRequestValidator injectableUserIdRequestValidator)
    {
        RuleFor(x => x as InjectableObjectIdRequest)
            .SetValidator(injectableUserIdRequestValidator);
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
        _userGuildRelationRepository = userGuildRelationRepository;
    }

    /// <inheritdoc />
    public Task<Dictionary<Guid, string>> HandleAsync(GetGuildsQuery query, CancellationToken cancellationToken = default)
        => _userGuildRelationRepository.GetDictionaryByUserIdAsync(query.ObjectId!.Value, cancellationToken);
}