using Microsoft.EntityFrameworkCore;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="Event"/> entity.
/// </summary>
public class EventRepository : IEventRepository
{
    private readonly DbSet<Event> _events;
    private readonly IMapperProvider _mapperProvider;

    public EventRepository(IApplicationContext context, IMapperProvider mapperProvider)
    {
        _events = context.Events ?? throw new ArgumentNullException(nameof(context));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<T[]> ListAsync<T>(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
        => await _events
            .AsNoTracking()
            .Where(x => ids.Select(id => $"{DocumentType.EventDocument}|{id}").Contains(x.Id))
            .OrderByDescending(x => x.Date)
            .ProjectTo<T>(_mapperProvider)
            .ToArrayAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<Event> CreateAsync(Event @event, CancellationToken cancellationToken = default)
    {
        var result = await _events
            .AddAsync(@event, cancellationToken);

        return result.Entity;
    }
}
