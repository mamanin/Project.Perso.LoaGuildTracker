using System.ComponentModel.DataAnnotations;

namespace WildGrowth.Infrastructure.Options;

/// <summary>
///     Options for the application.
/// </summary>
public class ApplicationOptions
{
    /// <summary>
    ///		The options key.
    /// </summary>
    public const string OptionsKey = "Application";
    
    /// <summary>
    ///		The options key.
    /// </summary>
    public const string AllowCorsClientApp = "AllowCorsClientApp";

    /// <summary>
    ///     The tenant id.
    /// </summary>
    [Required]
    public required string ClientAppUrl { get; init; }
}
