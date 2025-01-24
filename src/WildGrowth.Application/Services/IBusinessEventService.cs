using WildGrowth.BusinessEvents.BusinessEvents.Abstractions;

namespace WildGrowth.Application.Services;

/// <summary>
///     Service for publishing <see cref="BusinessEvents"/>.
/// </summary>
public interface IBusinessEventService
{
    /// <summary>
    ///     Gets the client channel access URI for a user.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="channel"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Uri> GetClientChannelAccessUriAsync(string userId, string channel, CancellationToken cancellationToken = default);
    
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
