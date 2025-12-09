using System.ComponentModel.DataAnnotations;
using WildGrowth.Options.Abstractions;

namespace WildGrowth.Options;

/// <summary>
///     Options for the authorization.
/// </summary>
#pragma warning disable S101 // Types should be named in PascalCase
public class Adb2cOptions : ISettingOptions
#pragma warning restore S101
{
    /// <inheritdoc />
    public static string OptionsKey => "B2cAuthentication";

    /// <summary>
    ///     ADB2c instance.
    /// </summary>
    [Required, RegularExpression(@"^https:\/\/.[a-zA-Z]+.b2clogin.com$", ErrorMessage = $"{nameof(TenantId)} must be a valid instance.")]
    public string? Instance { get; init; }

    /// <summary>
    ///     ADB2c tenant id.
    /// </summary>
    [Required]
    public string? TenantId { get; init; }

    /// <summary>
    ///     ADB2c domain.
    /// </summary>
    [Required, RegularExpression("^[a-zA-Z]+.onmicrosoft.com$", ErrorMessage = $"{nameof(Domain)} must be a valid domain.")]
    public string? Domain { get; init; }

    /// <summary>
    ///     ADB2c sign up sign in policy id.
    /// </summary>
    [Required]
    public string? SignUpSignInPolicyId { get; init; }

    /// <summary>
    ///     ADB2c client id.
    /// </summary>
    [Required]
    public string? ClientId { get; init; }
}
