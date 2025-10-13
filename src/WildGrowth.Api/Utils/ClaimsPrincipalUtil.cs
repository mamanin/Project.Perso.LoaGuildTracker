using System.Security.Claims;

namespace WildGrowth.Utils;

/// <summary>
///     Token utilities.
/// </summary>
public static class ClaimsPrincipalUtil
{
    /// <summary>
    ///     Object identifier claim type.
    /// </summary>
    public const string SubClaimType = "/claims/nameidentifier";

    /// <summary>
    ///     Object identifier claim type.
    /// </summary>
    public const string NameClaimType = "name";

    /// <summary>
    ///     Get the user id from the <see cref="ClaimsPrincipal"/>.
    /// </summary>
    /// <param name="claimsPrincipal"></param>
    /// <param name="claimType"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static string GetClaim(this ClaimsPrincipal claimsPrincipal, string claimType)
    {
        var claim = claimsPrincipal.Claims
            .FirstOrDefault(x => x.Type.Contains(claimType, StringComparison.InvariantCulture))
            ?.Value;

        return string.IsNullOrWhiteSpace(claim)
            ? throw new InvalidOperationException($"The endpoint requires authorization to be able to retrieve the {claimType}.")
            : claim;
    }
}
