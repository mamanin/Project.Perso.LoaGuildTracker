using Microsoft.EntityFrameworkCore;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Application.Contexts;

/// <summary>
///     Application context for the current application.
/// </summary>
public interface IApplicationContext
{
    /// <summary>
    ///     <see cref="User"/> DbSet.
    /// </summary>
    public DbSet<User> Users { get; }
    /// <summary>
    ///     <see cref="Character"/> DbSet.
    /// </summary>
    public DbSet<Character> Characters { get; }
    
    /// <summary>
    ///     <see cref="Guild"/> DbSet.
    /// </summary>
    public DbSet<Guild> Guilds { get; }


    /// <summary>
    ///     <see cref="Raid"/> DbSet.
    /// </summary>
    public DbSet<Raid> Raids { get; }

    /// <summary>
    ///     <see cref="Class"/> DbSet.
    /// </summary>
    public DbSet<Class> Classes { get; }
}
