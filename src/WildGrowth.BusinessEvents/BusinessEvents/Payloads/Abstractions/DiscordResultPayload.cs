using System.Text.Json.Serialization;

namespace WildGrowth.BusinessEvents.Payloads.Abstractions;

/// <summary>
///     Abstract base class for Discord result payloads.
/// </summary>
/// <remarks>
///     ⚠️ Registering the derived types here is crucial for proper serialization and deserialization of the payloads.
///     If not, the deserialisation process will fail at runtime.
/// </remarks>
/// <seealso cref="DiscordEnvelopeBusinessEvent"/>
[JsonDerivedType(typeof(DiscordErrorPayload))]
[JsonDerivedType(typeof(DiscordServerRegistrationPayload))]
public abstract class DiscordResultPayload;
