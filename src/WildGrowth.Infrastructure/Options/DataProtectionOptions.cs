using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the data protection.
/// </summary>
public class DataProtectionOptions : ISettingOptions
{
    /// <summary>
    ///     Blob storage URI for the data protection keys.
    /// </summary>
    [Required]
    public required string BlobStorageUri { get; init; }

    /// <summary>
    ///     Key vault key URI for the data protection keys.
    /// </summary>
    [Required]
    public required string KeyVaultKeyUri { get; init; }

    /// <inheritdoc />
    public static string OptionsKey
    {
        get => "DataProtection";
    }
}
