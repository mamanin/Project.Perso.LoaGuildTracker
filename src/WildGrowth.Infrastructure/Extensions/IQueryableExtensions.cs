using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Application.Mappers;
using WildGrowth.Application.Application.Models.Responses;

namespace WildGrowth.Infrastructure.Extensions;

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
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IQueryable<TOut> ProjectTo<TOut>(this IQueryable<object> source)
    {
        var methods = source
            .ElementType
            .RetrieveMapperMethods<TOut>();

        return methods.Count switch
        {
            1 => source
                .Select(x => (TOut)methods[0]
                    .Invoke(null,
                        new[]
                        {
                            x
                        })!),
            0 => throw new InvalidOperationException(
                $"No mapper found with the attribute {nameof(ProjectableAttribute)}, for the mapping from {source.ElementType} to {typeof(TOut).Name}."),
            _ => throw new InvalidOperationException($"Multiple mappers found, for the mapping from {source.ElementType} to {typeof(TOut).Name}.")
        };
    }
}
