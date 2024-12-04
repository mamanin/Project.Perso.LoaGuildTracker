using System.ComponentModel.DataAnnotations;

namespace WildGrowth.Infrastructure.Options;

/// <summary>
///     Options for the cosmos database.
/// </summary>
public class CosmosOptions
{
    /// <summary>
    ///		The options key.
    /// </summary>
    public const string OptionsKey = "CosmosDB";

    /// <summary>
    ///		Connection string to the cosmos database.
    /// </summary>
    [Required]
    public required string ConnectionString { get; set; }

    /// <summary>
    ///		Databse name.
    /// </summary>
    [Required]
    public required string DatabaseName { get; set; }

    /// <summary>
    ///		 Container name for the configuration.
    /// </summary>
    [Required]
    public required string ConfigurationContainerName { get; set; }

    /// <summary>
    ///		 Container name for the data.
    /// </summary>
    [Required]
    public required string DataContainerName { get; set; }

    /// <summary>
    ///		 Container name for the data.
    /// </summary>
    [Required]
    public required string EventContainerName { get; set; }
}