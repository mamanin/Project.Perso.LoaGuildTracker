using Microsoft.EntityFrameworkCore;
using WildGrowth.Infrastructure.Persistance.Internal;

namespace EDFENR.Cloud.Services.Installations.Application;

/// <summary>
///     Interface to define system specific behaviors on DbContext
/// </summary>
public interface ISystemContext
{
    /// <summary>
    ///     Integration event logs
    /// </summary>
    public DbSet<BusinessEventLog> IntegrationEventLogs { get; }

    /// <summary>
    ///     Save changes directly without any oevent handling
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public Task<int> SaveChangesDirectAsync(CancellationToken cancellationToken);
}