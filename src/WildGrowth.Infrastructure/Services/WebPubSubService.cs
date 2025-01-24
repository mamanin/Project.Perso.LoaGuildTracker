using System.Text.Json;
using Azure.Core;
using Azure.Messaging.WebPubSub;
using WildGrowth.Application.Services;
using WildGrowth.BusinessEvents.BusinessEvents.Abstractions;

namespace WildGrowth.Infrastructure.Services;

/// <summary>
///     Service for publishing <see cref="BusinessEvents"/> to Azure Web PubSub.
/// </summary>
public class WebPubSubService : IBusinessEventService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly WebPubSubServiceClient _webPubSubServiceClient;

    public WebPubSubService(WebPubSubServiceClient webPubSubServiceClient)
    {
        _webPubSubServiceClient = webPubSubServiceClient;
    }

    /// <inheritdoc />
    public Task<Uri> GetClientChannelAccessUriAsync(string userId, string channel, CancellationToken cancellationToken = default)
        => _webPubSubServiceClient.GetClientAccessUriAsync(
            userId: userId,
            groups: [channel],
            cancellationToken: cancellationToken);

    /// <inheritdoc />
    public Task PublishToChannelAsync<T>(string channel, T businessEvent, CancellationToken cancellationToken = default) where T : BusinessEvent
        => _webPubSubServiceClient.SendToGroupAsync(
            channel,
            JsonSerializer.Serialize(businessEvent, _jsonOptions),
            ContentType.ApplicationJson);
}
