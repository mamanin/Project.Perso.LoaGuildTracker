using Azure.Messaging.WebPubSub;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Services;

namespace WildGrowth.Application.Application.Queries;

/// <summary>
///     Query to get a quild
/// </summary>
public class GetGuildConnexionInformationQuery : InjectableObjectIdRequest, IQuery<PubSubConnexionResponse>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }
}

/// <summary>
///     Validator for the <see cref="GetGuildConnexionInformationQuery"/>.
/// </summary>
public class GetGuildConnexionInformationQueryValidator : AbstractValidator<GetGuildConnexionInformationQuery>
{
    public GetGuildConnexionInformationQueryValidator(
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
///     Handler for the <see cref="GetGuildConnexionInformationQuery"/>.
/// </summary>
public class GetGuildConnexionInformationQueryHandler : IQueryHandler<GetGuildConnexionInformationQuery, PubSubConnexionResponse>
{
    private readonly WebPubSubServiceClient _serviceClient;

    public GetGuildConnexionInformationQueryHandler(WebPubSubServiceClient serviceClient)
    {
        _serviceClient = serviceClient;
    }

    /// <inheritdoc />
    public async Task<PubSubConnexionResponse> HandleAsync(GetGuildConnexionInformationQuery query, CancellationToken cancellationToken = default)
    {
        var uri = await _serviceClient.GetClientAccessUriAsync(
            userId: query.ObjectId.ToString(),
            groups: [query.GuildId.ToString()], 
            cancellationToken: cancellationToken);

        return new PubSubConnexionResponse
        {
            Url = uri.AbsoluteUri
        };
    }
}
