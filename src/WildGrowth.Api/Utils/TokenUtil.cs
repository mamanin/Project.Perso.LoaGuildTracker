using System.Security.Claims;

namespace WildGrowth.Api.Utils;

/// <summary>
///     Token utilities.
/// </summary>
public static class TokenUtil
{
    /// <summary>
    ///     Object identifier claim type.
    /// </summary>
    private const string OidClaimType = "/objectidentifier";

    /// <summary>
    ///     Get the user id from the <see cref="ClaimsPrincipal"/>.
    /// </summary>
    /// <param name="claimsPrincipal"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static Guid GetUserId(this ClaimsPrincipal claimsPrincipal)
    {
        var oidClaim = claimsPrincipal.Claims
            .FirstOrDefault(x => x.Type.Contains(OidClaimType))
            ?.Value;

        if (string.IsNullOrEmpty(oidClaim) || Guid.TryParse(oidClaim, out var userId) is false)
            throw new InvalidOperationException("The endpoint requires authorization to be able to retrieve the oid.");

        return userId;
    }
}
