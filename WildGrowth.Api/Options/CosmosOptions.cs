using System.ComponentModel.DataAnnotations;

namespace WildGrowth.Api.Options;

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
	///		 Gets or sets the connection string to the cosmos database.
	/// </summary>
	[Required]
	public string? ConnectionString { get; set; }
	
	/// <summary>
	///		 Gets or sets the database name.
	/// </summary>
	[Required]
	public string? DatabaseName { get; set; }
	
	/// <summary>
	///		 Gets or sets the container name.
	/// </summary>
	[Required]
	public string? ContainerName { get; set; }
}