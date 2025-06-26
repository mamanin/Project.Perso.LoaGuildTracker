using WildGrowth.BusinessEvents.Abstractions;

namespace WildGrowth.Services;

/// <summary>
///     Service for publishing <see cref="BusinessEvents"/>.
/// </summary>
public interface IWebPubSubService
{
    /// <summary>
    ///     Gets the client channel access URI for a user.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="groups"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Uri> GetClientChannelAccessUriAsync(string userId, IEnumerable<string> groups, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Publishes a <see cref="BusinessEvent"/> to a channel.
    /// </summary>
    /// <param name="channel"></param>
    /// <param name="businessEvent"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    Task PublishToChannelAsync<T>(string channel, T businessEvent, CancellationToken cancellationToken = default) where T : BusinessEvent;
}
