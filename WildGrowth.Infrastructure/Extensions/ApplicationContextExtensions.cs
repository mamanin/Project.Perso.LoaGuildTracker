using Microsoft.EntityFrameworkCore;
using WildGrowth.Infrastructure.Persistence;

namespace WildGrowth.Infrastructure.Extensions;

/// <summary>
///     Extensions for <see cref="ApplicationContext"/>.
/// </summary>
public static class ApplicationContextExtensions
{
    private const string _baseNamespace = "WildGrowth.Domain.Entities";

    /// <summary>
    ///     Sets the entity container for the given model builder.
    /// </summary>
    /// <param name="modelBuilder"></param>
    /// <param name="containerName"></param>
    /// <returns></returns>
    public static ModelBuilder SetEntityContainer(this ModelBuilder modelBuilder, string containerName)
    {
        // ⚠️ Add the model in the correct container to map the entities to the correct container
        var entityTypes = modelBuilder
            .Model
            .GetEntityTypes()
            .Where(e => e.ClrType.Namespace != null
                        && e.ClrType.Namespace.Equals($"{_baseNamespace}.{containerName}")
                        && !e.IsOwned())
            .ToList();

        foreach (var entityType in entityTypes)
        {
            modelBuilder
                .Entity(entityType.ClrType)
                .ToContainer(containerName);
        }

        return modelBuilder;
    }
}
