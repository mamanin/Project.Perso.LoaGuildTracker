using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WildGrowth.Application.Contexts;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Infrastructure.Application;
using WildGrowth.Infrastructure.Extensions;
using WildGrowth.Infrastructure.Infrastructure;
using WildGrowth.Infrastructure.Options;

namespace WildGrowth.Infrastructure.Persistence;

/// <summary>
///     Application context for the current application.
/// </summary>
public class ApplicationContext : DbContext, IUnitOfWorkHandler, IApplicationContext, ISystemContext
{
    // private readonly ILogger<ApplicationContext> _logger;
    private readonly IPublisher _publisher;
    private readonly CosmosOptions _cosmosOptions;

    private bool _disposed;

    /// <summary>
    ///     Obtain a new instance of <see cref="ApplicationContext" />.
    /// </summary>
    /// <param name="options"></param>
    /// <param name="publisher"></param>
    /// <param name="cosmosOptions"></param>
    public ApplicationContext(
        DbContextOptions<ApplicationContext> options,
        IPublisher publisher,
        IOptions<CosmosOptions> cosmosOptions)
        : base(options)
    {
        _publisher = publisher;
        _cosmosOptions = cosmosOptions.Value;
    }

    /// <inheritdoc />
    public DbSet<Raid> Raids => Set<Raid>();
    /// <inheritdoc />
    public DbSet<Class> Classes => Set<Class>();

    /// <inheritdoc />
    public Task<int> SaveChangesDirectAsync(CancellationToken cancellationToken)
        => base.SaveChangesAsync(true, cancellationToken);
    
    /// <inheritdoc />
    public async Task<int> SaveChangesAndPublishEventsAsync(CancellationToken cancellationToken)
    {
        var domainEntities = ChangeTracker
            .Entries<DomainEntity>()
            .Where(x => x.Entity.DomainEvents.Count > 0)
            .ToList();

        foreach (var domainEvent in domainEntities.SelectMany(de => de.Entity.DomainEvents))
        {
            await _publisher.Publish(domainEvent, cancellationToken);
        }

        foreach (var domainEntity in domainEntities)
        {
            domainEntity.Entity.DomainEvents.Clear();
        }

        return await SaveChangesDirectAsync(cancellationToken);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Retrieve all IEntityTypeConfiguration implemented types in the current assembly
        modelBuilder
            .ApplyConfigurationsFromAssembly(typeof(InfrastructureTargetAssembly).Assembly);

        // modelBuilder
        //     .SetEntityContainer(_cosmosOptions.DataContainerName);
        modelBuilder
            .SetEntityContainer(_cosmosOptions.ConfigurationContainerName);
        modelBuilder
            .SetEntityContainer(_cosmosOptions.EventContainerName);

        base.OnModelCreating(modelBuilder);
    }

    ~ApplicationContext()
    {
        Dispose();
    }

    public new void Dispose()
    {
        base.Dispose();
        
        if (_disposed)
            return;

        _disposed = true;
    }

    protected virtual void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}