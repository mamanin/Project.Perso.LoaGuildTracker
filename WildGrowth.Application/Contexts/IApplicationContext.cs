using Microsoft.EntityFrameworkCore;
using WildGrowth.Domain.Entities;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Contexts;

/// <summary>
///     Application context for the current application.
/// </summary>
public interface IApplicationContext
{ 
    /// <summary>
    ///     Raids DbSet.
    /// </summary>
    public DbSet<RaidEntity> Raids { get; }
}