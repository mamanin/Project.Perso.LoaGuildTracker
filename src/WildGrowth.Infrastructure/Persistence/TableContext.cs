using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WildGrowth.Core.Mediator.Busses;
using WildGrowth.Domain.Entities.Tables;
using WildGrowth.Domain.Entities.Tables.Abstractions;
using WildGrowth.Domain.Events.Abstractions;
using WildGrowth.Extensions;
using WildGrowth.Infrastructure.Behaviors;
using WildGrowth.Infrastructure.Clients;
using WildGrowth.Infrastructure.Contexts;
using WildGrowth.Options;
using WildGrowth.Repositories.Tables.Clients;

namespace WildGrowth.Persistence;

/// <summary>
///     Implementation of <see cref="ITableContext" /> and <see cref="IUnitOfWorkTableBehavior" /> that provides a way to
///     register and publish <see cref="DomainEvent" />.
/// </summary>
public class TableContext : StorageAccountContext, ITableContext, IUnitOfWorkTableBehavior
{
    /// <summary>
    ///     Publisher for the <see cref="TableContext" />.
    /// </summary>
    private readonly INotificationBus _bus;

    /// <summary>
    ///     Logger for the <see cref="TableContext" />.
    /// </summary>
    private readonly ILogger<TableContext> _logger;

    /// <summary>
    ///     Options for the <see cref="TableContext" />.
    /// </summary>
    private readonly IOptions<TableStorageOptions> _options;

    /// <summary>
    ///     Initializes a new instance of the <see cref="TableContext" /> class.
    /// </summary>
    /// <param name="tableSetService"></param>
    /// <param name="logger"></param>
    /// <param name="bus"></param>
    /// <param name="options"></param>
    public TableContext(
        TableSetService tableSetService,
        ILogger<TableContext> logger,
        INotificationBus bus,
        IOptions<TableStorageOptions> options)
        : base(tableSetService)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <inheritdoc />
    public ITableSet<GuildCharacterRelation> GuildCharacterRelations
    {
        get => Set<GuildCharacterRelation>(_options.Value.GuildCharacterTableName);
    }

    /// <inheritdoc />
    public ITableSet<UserGuildRelation> UserGuildRelations
    {
        get => Set<UserGuildRelation>(_options.Value.UserGuildTableName);
    }

    /// <inheritdoc />
    public ITableSet<UserCharacterRelation> UserCharacterRelations
    {
        get => Set<UserCharacterRelation>(_options.Value.UserCharacterTableName);
    }

    /// <inheritdoc />
    public ITableSet<GuildSharedCode> GuildSharedCodes
    {
        get => Set<GuildSharedCode>(_options.Value.GuildSharedCodesTableName);
    }

    /// <inheritdoc />
    public ITableSet<UserAccessRole> UserAccessRoles
    {
        get => Set<UserAccessRole>(_options.Value.UserAccessRolesTableName);
    }

    /// <inheritdoc />
    public async Task SaveChangesAndPublishEventsAsync(CancellationToken cancellationToken = default)
    {
        await Task.WhenAll(TablesSets.Select(tableSet => PublishEventsAsync(tableSet, cancellationToken)));

        await SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    ///     Publishes <see cref="IDomainEvent" /> for a <see cref="ITableSet{T}" />.
    /// </summary>
    /// <param name="tableSet"></param>
    /// <param name="cancellationToken"></param>
    private async Task PublishEventsAsync(ITableSet tableSet, CancellationToken cancellationToken = default)
    {
        var notifyingTableEntities = tableSet
            .Entities
            .OfType<NotifyingTableEntity>()
            .ToList();

        foreach (var domainEvent in notifyingTableEntities.SelectMany(e => e.DomainEvents))
        {
            _logger.InfoPublishingDomainEvent(domainEvent.GetType().Name);
            await _bus.PublishNotificationAsync(domainEvent);
        }

        foreach (var notifyingTableEntity in notifyingTableEntities)
        {
            notifyingTableEntity.DomainEvents.Clear();
        }
    }
}
