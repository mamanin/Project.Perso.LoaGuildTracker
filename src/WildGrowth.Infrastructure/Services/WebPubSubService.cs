using System.Text.Json;
using Azure;
using Azure.Core;
using Azure.Messaging.WebPubSub;
using Microsoft.Extensions.Logging;
using WildGrowth.BusinessEvents.Abstractions;
using WildGrowth.Extensions;

namespace WildGrowth.Services;

/// <summary>
///     Service for publishing <see cref="BusinessEvents"/> to Azure Web PubSub.
/// </summary>
public class WebPubSubService : IWebPubSubService
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly ILogger<WebPubSubService> _logger;
    private readonly WebPubSubServiceClient _webPubSubServiceClient;

    public WebPubSubService(ILogger<WebPubSubService> logger, WebPubSubServiceClient webPubSubServiceClient)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _webPubSubServiceClient = webPubSubServiceClient ?? throw new ArgumentNullException(nameof(webPubSubServiceClient));
    }

    /// <inheritdoc />
    public Task<Uri> GetClientChannelAccessUriAsync(string userId, IEnumerable<string> groups, CancellationToken cancellationToken = default)
        => _webPubSubServiceClient.GetClientAccessUriAsync(
            userId: userId,
            groups: groups,
            cancellationToken: cancellationToken
        );

    /// <inheritdoc />
    public Task PublishToChannelAsync<T>(string channel, T businessEvent, CancellationToken cancellationToken = default) where T : BusinessEvent
    {
        _logger.InfoPublishingBusinessEvent(DateTime.Now, businessEvent.EventName);

        return _webPubSubServiceClient.SendToGroupAsync(
            channel,
            JsonSerializer.Serialize(businessEvent, _jsonOptions),
            ContentType.ApplicationJson,
            context: new RequestContext
            {
                CancellationToken = cancellationToken
            }
        );
    }
}
