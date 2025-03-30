using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Extensions;
using WildGrowth.Infrastructure.Behaviors;
using WildGrowth.Options;

namespace WildGrowth.Persistence;

/// <summary>
///     Implementation of the <see cref="IApplicationContext" /> and <see cref="IUnitOfWorkApplicationBehavior" /> that provides a way to register and publish <see cref="DomainEvent" />.
/// </summary>
public class ApplicationContext : DbContext, IUnitOfWorkApplicationBehavior, IApplicationContext
{
    private readonly ILogger<ApplicationContext> _logger;
    private readonly IPublisher _publisher;
    private readonly CosmosOptions _cosmosOptions;

    /// <inheritdoc />
    public DbSet<User> Users => Set<User>();

    /// <inheritdoc />
    public DbSet<UserPreferences> UsersPreferences => Set<UserPreferences>();

    /// <inheritdoc />
    public DbSet<Character> Characters => Set<Character>();

    /// <inheritdoc />
    public DbSet<Guild> Guilds => Set<Guild>();

    /// <inheritdoc />
    public DbSet<Raid> Raids => Set<Raid>();

    /// <inheritdoc />
    public DbSet<Class> Classes => Set<Class>();

    /// <summary>
    ///     Obtain a new instance of <see cref="ApplicationContext" />.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="options"></param>
    /// <param name="publisher"></param>
    /// <param name="cosmosOptions"></param>
    public ApplicationContext(
        ILogger<ApplicationContext> logger,
        DbContextOptions<ApplicationContext> options,
        IPublisher publisher,
        IOptions<CosmosOptions> cosmosOptions)
        : base(options)
    {
        _logger = logger;
        _publisher = publisher;
        _cosmosOptions = cosmosOptions.Value;
    }

    /// <summary>
    ///     Save changes directly to the database.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private Task<int> SaveChangesDirectAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(true, cancellationToken);

    /// <inheritdoc />
    public async Task<int> SaveChangesAndPublishEventsAsync(CancellationToken cancellationToken = default)
    {
        var domainEntities = ChangeTracker
            .Entries<DomainEntity>()
            .Where(x => x.Entity.DomainEvents.Count > 0)
            .ToList();

        foreach (var domainEvent in domainEntities.SelectMany(de => de.Entity.DomainEvents))
        {
            _logger.InfoPublishingDomainEvent(domainEvent.GetType().Name);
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

        modelBuilder
            .SetEntityContainer(_cosmosOptions.DataContainerName);
        modelBuilder
            .SetEntityContainer(_cosmosOptions.ConfigurationContainerName);

        base.OnModelCreating(modelBuilder);
    }

    ~ApplicationContext()
    {
        Dispose();
    }
}
