using System.ComponentModel.DataAnnotations;

namespace WildGrowth.Api.Options;

/// <summary>
///     Options for the authorization.
/// </summary>
public class Adb2cAuthenticationOptions
{
    /// <summary>
    ///		The options key.
    /// </summary>
    public const string OptionsKey = "ADB2cAuthentication";

    /// <summary>
    ///     Gets or sets the instance.
    /// </summary>
    [Required]
    public string? Instance { get; set; }
    
    /// <summary>
    ///     Gets or sets the tenant id.
    /// </summary>
    [Required]
    public string? TenantId { get; set; }
    
    /// <summary>
    ///     Gets or sets the client id.
    /// </summary>
    [Required]
    public string? ClientId { get; set; }
    
    /// <summary>
    ///     Gets or sets the sign-up sign in policy id.
    /// </summary>
    [Required]
    public string? SignUpSignInPolicyId { get; set; }
}