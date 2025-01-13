using System.ComponentModel.DataAnnotations;

namespace WildGrowth.Infrastructure.Options;

/// <summary>
///     Options for azure.
/// </summary>
public class AzureOptions
{
    /// <summary>
    ///		The options key.
    /// </summary>
    public const string OptionsKey = "AzureCommon";

    /// <summary>
    ///     The tenant id.
    /// </summary>
    [Required]
    public required string TenantId { get; init; }
}
