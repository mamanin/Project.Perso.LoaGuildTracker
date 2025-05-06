using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the application.
/// </summary>
public class ClientApplicationOptions : ISettingOptions
{
    /// <inheritdoc />
    public static string OptionsKey => "ClientApp";

    /// <summary>
    ///		Allow CORS for the client app.
    /// </summary>
    public const string AllowCorsClientApp = "AllowCorsClientApp";

    /// <summary>
    ///     The client app URL.
    /// </summary>
    [Required]
    public required string Endpoint { get; init; } = "*";
}
