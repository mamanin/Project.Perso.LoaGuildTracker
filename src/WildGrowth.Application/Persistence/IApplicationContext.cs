using Microsoft.EntityFrameworkCore;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Entities.Configurations;

namespace WildGrowth.Persistence;

/// <summary>
///     Application context for the current application.
/// </summary>
public interface IApplicationContext
{
    /// <summary>
    ///     <see cref="User" /> DbSet.
    /// </summary>
    DbSet<User> Users { get; }

    /// <summary>
    ///     <see cref="UserPreferences" /> DbSet.
    /// </summary>
    DbSet<UserPreferences> UsersPreferences { get; }

    /// <summary>
    ///     <see cref="Character" /> DbSet.
    /// </summary>
    DbSet<Character> Characters { get; }

    /// <summary>
    ///     <see cref="Guild" /> DbSet.
    /// </summary>
    DbSet<Guild> Guilds { get; }

    /// <summary>
    ///     <see cref="Raid" /> DbSet.
    /// </summary>
    DbSet<Raid> Raids { get; }

    /// <summary>
    ///     <see cref="Class" /> DbSet.
    /// </summary>
    DbSet<Class> Classes { get; }
}
