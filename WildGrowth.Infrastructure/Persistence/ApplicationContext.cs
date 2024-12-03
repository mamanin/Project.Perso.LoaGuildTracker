using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WildGrowth.Application.Contexts;
using WildGrowth.Domain.Entities.Abstractions;
using WildGrowth.Domain.Entities.Configurations;
using WildGrowth.Infrastructure.Application;
using WildGrowth.Infrastructure.Extensions;
using WildGrowth.Infrastructure.Infrastructure;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Persistence.Internal;

namespace WildGrowth.Infrastructure.Persistence;

/// <summary>
///     Application context for the current application.
/// </summary>
public class ApplicationContext : DbContext, IUnitOfWorkHandler, ITransactionHandler, IApplicationContext,
    ISystemContext
{
    private readonly ILogger<ApplicationContext> _logger;
    private readonly IPublisher _publisher;
    private readonly CosmosOptions _cosmosOptions;

    private IDbContextTransaction? _currentTransaction;
    private bool _disposed;

    /// <summary>
    ///     Obtain a new instance of <see cref="ApplicationContext" />.
    /// </summary>
    /// <param name="options"></param>
    /// <param name="publisher"></param>
    /// <param name="logger"></param>
    /// <param name="cosmosOptions"></param>
    public ApplicationContext(
        DbContextOptions<ApplicationContext> options,
        IPublisher publisher,
        ILogger<ApplicationContext> logger,
        IOptions<CosmosOptions> cosmosOptions)
        : base(options)
    {
        _publisher = publisher;
        _logger = logger;
        _cosmosOptions = cosmosOptions.Value;
    }

    /// <inheritdoc />
    public DbSet<RaidEntity> Raids => Set<RaidEntity>();

    /// <inheritdoc />
    public DbSet<BusinessEventLog> IntegrationEventLogs => Set<BusinessEventLog>();

    /// <inheritdoc />
    public Task<int> SaveChangesDirectAsync(CancellationToken cancellationToken)
        => base.SaveChangesAsync(
            true,
            cancellationToken);

    /// <inheritdoc />
    public bool HasActiveTransaction => _currentTransaction != null;

    /// <inheritdoc />
    public Guid GetTransactionIdentifier()
    {
        if (_currentTransaction is null)
            throw new InvalidOperationException("No transaction found");

        return _currentTransaction.TransactionId;
    }

    /// <inheritdoc />
    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        if (_currentTransaction is not null)
            throw new InvalidOperationException(
                "A new transaction could not be created while another one is available.");

        _currentTransaction = await Database.BeginTransactionAsync(cancellationToken);
        return _currentTransaction;
    }

    /// <inheritdoc />
    public async Task CommitTransactionAsync(IDbContextTransaction transaction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction, nameof(transaction));

        if (transaction != _currentTransaction)
            throw new InvalidOperationException($"Transaction {transaction.TransactionId} is not current");

        // Nothing could be cancelled here has everything has been handled and potentially external events has been sended
        try
        {
            // Save all entities changes by the event handlers
            await SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            // Rollback eventually in case of a problem has generated on the SaveChangesAsync call.
            await RollbackTransactionAsync(CancellationToken.None);
            throw;
        }
        finally
        {
            if (_currentTransaction != null)
            {
                _currentTransaction.Dispose();
                _currentTransaction = null;
            }
        }
    }

    /// <inheritdoc />
    public async Task RollbackTransactionAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (_currentTransaction is not null)
            {
                await _currentTransaction.RollbackAsync(cancellationToken);
            }
            else
            {
                _logger.WarningUnableToRollbackTransactionMissing();
            }
        }
        finally
        {
            if (_currentTransaction is not null)
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }
    }

    /// <inheritdoc />
    public IExecutionStrategy CreateExecutionStrategy()
    {
        return Database.CreateExecutionStrategy();
    }

    public new void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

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

        // Save entities / aggregation roots
        return await SaveChangesAsync(cancellationToken);
    }

    ~ApplicationContext()
    {
        Dispose(false);
    }

    protected virtual void Dispose(bool disposing)
    {
        base.Dispose();
        if (_disposed)
            return;
        if (disposing)
            _currentTransaction?.Dispose();

        _disposed = true;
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
        modelBuilder
            .SetEntityContainer(_cosmosOptions.EventContainerName);

        base.OnModelCreating(modelBuilder);
    }

    protected virtual void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}