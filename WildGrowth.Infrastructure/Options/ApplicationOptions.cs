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
    ///     The tenant id.
    /// </summary>
    [Required]
    public required string TenantId { get; init; }
}
