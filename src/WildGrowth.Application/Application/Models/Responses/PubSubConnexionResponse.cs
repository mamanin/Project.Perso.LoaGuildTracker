namespace WildGrowth.Application.Application.Models.Responses;

/// <summary>
///     Response for the pubsub connexion information.
/// </summary>
public class PubSubConnexionResponse
{
    /// <summary>
    ///     The url to connect to the pubsub
    /// </summary>
    public required string Url { get; set; }
}
