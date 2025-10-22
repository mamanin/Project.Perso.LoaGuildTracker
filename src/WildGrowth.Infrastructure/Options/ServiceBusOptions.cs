using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the service bus service.
/// </summary>
public class ServiceBusOptions : ISettingOptions
{
    /// <inheritdoc />
    public static string OptionsKey => "ServiceBus";

    /// <summary>
    ///     Endpoint to the service bus service.
    /// </summary>
    [Required]
    public required string Endpoint { get; init; }

    /// <summary>
    ///     Name of the queue for the characters tracker reset messages.
    /// </summary>
    [Required]
    public required string CharactersTrackerResetQueueName { get; init; }

    /// <summary>
    ///     Name of the queue for the event notification messages.
    /// </summary>
    [Required]
    public required string EventNotificationQueueName { get; init; }

    /// <summary>
    ///     Name of the queue for the event command messages.
    /// </summary>
    [Required]
    public required string EventCommandQueueName { get; init; }
}
