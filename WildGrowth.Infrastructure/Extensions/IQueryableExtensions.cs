using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WildGrowth.Application;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Responses;

namespace WildGrowth.Infrastructure.Extensions;

public static class IQueryableExtensions
{
    /// <summary>
    ///     Produce a paginated result from the given queryable data source
    /// </summary>
    /// <param name="source"></param>
    /// <param name="cancellationToken"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static async Task<ConfigurationListResponse<T>> ToConfigurationListResponseAsync<T>(
        this IQueryable<T> source,
        CancellationToken cancellationToken = default
    )
    {
        var items = await source
            .ToListAsync(cancellationToken);

        return new ConfigurationListResponse<T>(items);
    }

    /// <summary>
    ///     Projects each element of a sequence into a new form by incorporating the specified projection function.
    /// </summary>
    /// <param name="source"></param>
    /// <typeparam name="TIn"></typeparam>
    /// <typeparam name="TOut"></typeparam>
    /// <returns></returns>
    public static IQueryable<TOut> ProjectTo<TIn, TOut>(this IQueryable<TIn> source)
    {
        var mapperTypes = typeof(ApplicationTargetAssembly)
            .Assembly
            .GetTypes()
            .Where(t =>
                t.GetCustomAttributes(typeof(ProjectableAttribute), false).Length != 0)
            .ToList();

        if (mapperTypes.Count == 0)
            throw new InvalidOperationException("No mappers found.");

        List<MethodInfo> methods = [];

        mapperTypes.ForEach(mapperType =>
        {
            methods = methods
                .Concat(
                    mapperType
                        .GetMethods()
                        .Where(m =>
                            m.GetParameters().Length == 1 &&
                            m.GetParameters()[0].ParameterType == typeof(TIn) &&
                            m.ReturnType == typeof(TOut)))
                .ToList();
        });

        return mapperTypes.Count switch
        {
            1 => source.Select(x => (TOut)methods[0]
                .Invoke(null,
                    new object[]
                    {
                        x!
                    })!),
            0 => throw new InvalidOperationException($"No mapper found, for the mapping from {typeof(TIn).Name} to {typeof(TOut).Name}."),
            _ => throw new InvalidOperationException($"Multiple mappers found, for the mapping from {typeof(TIn).Name} to {typeof(TOut).Name}.")
        };
    }
}