using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WildGrowth.Core.Mediator.Busses;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Extensions;
using WildGrowth.Infrastructure;
using WildGrowth.Options;

namespace WildGrowth.Persistence;

/// <summary>
///     Implementation of the <see cref="IApplicationContext" /> and <see cref="IUnitOfWorkApplicationBehavior" /> that
///     provides a way to register and publish <see cref="DomainEvent" />.
/// </summary>
public class ApplicationContext : DbContext, IUnitOfWorkApplicationBehavior, IApplicationContext
{
    private readonly INotificationBus _bus;
    private readonly CosmosOptions _cosmosOptions;
    private readonly ILogger<ApplicationContext> _logger;

    /// <summary>
    ///     Obtain a new instance of <see cref="ApplicationContext" />.
    /// </summary>
    /// <param name="logger"></param>
    /// <param name="options"></param>
    /// <param name="bus"></param>
    /// <param name="cosmosOptions"></param>
    public ApplicationContext(
        ILogger<ApplicationContext> logger,
        DbContextOptions<ApplicationContext> options,
        INotificationBus bus,
        IOptions<CosmosOptions> cosmosOptions)
        : base(options)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        _cosmosOptions = cosmosOptions.Value ?? throw new ArgumentNullException(nameof(cosmosOptions));
    }

    /// <inheritdoc />
    public DbSet<User> Users
    {
        get => Set<User>();
    }

    /// <inheritdoc />
    public DbSet<UserPreferences> UsersPreferences
    {
        get => Set<UserPreferences>();
    }

    /// <inheritdoc />
    public DbSet<Character> Characters
    {
        get => Set<Character>();
    }

    /// <inheritdoc />
    public DbSet<Guild> Guilds
    {
        get => Set<Guild>();
    }

    /// <inheritdoc />
    public DbSet<Raid> Raids
    {
        get => Set<Raid>();
    }

    /// <inheritdoc />
    public DbSet<Class> Classes
    {
        get => Set<Class>();
    }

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
            await _bus.PublishNotificationAsync(domainEvent, cancellationToken);
        }

        foreach (var domainEntity in domainEntities)
        {
            domainEntity.Entity.DomainEvents.Clear();
        }

        return await SaveChangesDirectAsync(cancellationToken);
    }

    /// <summary>
    ///     Save changes directly to the database.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    private Task<int> SaveChangesDirectAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(true, cancellationToken);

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
