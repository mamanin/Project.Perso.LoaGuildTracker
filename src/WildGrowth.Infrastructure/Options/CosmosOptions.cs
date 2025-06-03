using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the cosmos database.
/// </summary>
public class CosmosOptions : ISettingOptions
{
    /// <summary>
    ///     Endpoint of the database.
    /// </summary>
    [Required]
    public required string Endpoint { get; init; }

    /// <summary>
    ///     Database name.
    /// </summary>
    [Required]
    public required string DatabaseName { get; init; }

    /// <summary>
    ///     Container name for the configurations.
    /// </summary>
    [Required]
    public required string ConfigurationContainerName { get; init; }

    /// <summary>
    ///     Container name for the data.
    /// </summary>
    [Required]
    public required string DataContainerName { get; init; }

    /// <inheritdoc />
    public static string OptionsKey
    {
        get => "CosmosDB";
    }
}
