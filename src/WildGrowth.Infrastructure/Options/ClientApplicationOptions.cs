using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the application.
/// </summary>
public class ClientApplicationOptions : ISettingOptions
{
    /// <summary>
    ///     Allow CORS for the client app.
    /// </summary>
    public const string AllowCorsClientApp = "AllowCorsClientApp";

    /// <summary>
    ///     The client app URL.
    /// </summary>
    public required string[] Endpoint { get; init; }

    /// <inheritdoc />
    public static string OptionsKey
    {
        get => "ClientApp";
    }
}
