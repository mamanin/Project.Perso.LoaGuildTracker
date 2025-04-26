using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Providers;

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

    /// <summary>
    ///     Project the given queryable data source to the given type.
    /// </summary>
    /// <param name="source"></param>
    /// <param name="mapperProvider"></param>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IQueryable<TOut> ProjectTo<TOut>(this IQueryable<object> source, IMapperProvider mapperProvider)
    {
        var method = mapperProvider
            .RetrieveMapperMethod<TOut>(source.ElementType);

        return source
            .Select(
                x => (TOut)method.Invoke(null,
                    new[]
                    {
                        x
                    })!);
    }
}
