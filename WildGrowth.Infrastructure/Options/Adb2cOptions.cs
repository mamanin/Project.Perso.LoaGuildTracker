using System.ComponentModel.DataAnnotations;

namespace WildGrowth.Infrastructure.Options;

/// <summary>
///     Options for the authorization.
/// </summary>
public class Adb2cOptions
{
    /// <summary>
    ///		The options key.
    /// </summary>
    public const string OptionsKey = "B2CAuthentication";

    /// <summary>
    ///     Gets or sets the instance.
    /// </summary>
    [Required]
    [RegularExpression(@"^https:\/\/.*.b2clogin.com$", ErrorMessage = $"{nameof(TenantId)} must be a valid instance.")]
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