using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Models.Responses;

namespace WildGrowth.Extensions;

/// <summary>
///     Extensions for <see cref="IQueryable{T}"/>.
/// </summary>
public static class IQueryableExtensions
{
    /// <summary>
    ///     Produce a paginated result from the given queryable data source.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static async Task<ConfigurationListResponse<T>> ToConfigurationListResponseAsync<T>(
        this IQueryable<T> source,
        CancellationToken cancellationToken
    )
    {
        var items = await source
            .ToListAsync(cancellationToken);

        return new ConfigurationListResponse<T>(items);
    }
}
