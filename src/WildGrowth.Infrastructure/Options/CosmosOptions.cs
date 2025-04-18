using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the cosmos database.
/// </summary>
public class CosmosOptions : ISettingOptions
{
    /// <summary>
    ///		The options key.
    /// </summary>
    public static string OptionsKey => "CosmosDB";

    /// <summary>
    ///		Connection string to the cosmos database.
    /// </summary>
    [Required]
    public required string ConnectionString { get; init; }

    /// <summary>
    ///		Database name.
    /// </summary>
    [Required]
    public required string DatabaseName { get; init; }

    /// <summary>
    ///		 Container name for the configurations.
    /// </summary>
    [Required]
    public required string ConfigurationContainerName { get; init; }

    /// <summary>
    ///		 Container name for the data.
    /// </summary>
    [Required]
    public required string DataContainerName { get; init; }
}
