using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Services;

namespace WildGrowth.Application.Queries;

/// <summary>
///     Query to get a quild
/// </summary>
public class GetGuildPubSubTokenQuery : InjectableObjectIdRequest, IQuery<PubSubConnexionResponse>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GetGuildPubSubTokenQuery" />.
/// </summary>
public class GetGuildPubSubTokenQueryValidator : AbstractValidator<GetGuildPubSubTokenQuery>
{
    public GetGuildPubSubTokenQueryValidator(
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
///     Handler for the <see cref="GetGuildPubSubTokenQuery" />.
/// </summary>
public class GetGuildPubSubTokenQueryHandler : IQueryHandler<GetGuildPubSubTokenQuery, PubSubConnexionResponse>
{
    private readonly IBusinessEventService _serviceClient;

    public GetGuildPubSubTokenQueryHandler(IBusinessEventService serviceClient)
    {
        _serviceClient = serviceClient ?? throw new ArgumentNullException(nameof(serviceClient));
    }

    /// <inheritdoc />
    public async Task<PubSubConnexionResponse> HandleAsync(GetGuildPubSubTokenQuery query, CancellationToken cancellationToken = default)
    {
        var uri = await _serviceClient.GetClientChannelAccessUriAsync(query.UserId.ToString(), query.GuildId.ToString(), cancellationToken);

        return new PubSubConnexionResponse
        {
            Url = uri.AbsoluteUri
        };
    }
}
