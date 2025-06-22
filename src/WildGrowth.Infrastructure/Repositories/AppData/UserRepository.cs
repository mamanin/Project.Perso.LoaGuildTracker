using Microsoft.EntityFrameworkCore;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Extensions;
using WildGrowth.Persistence;

namespace WildGrowth.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="User"/> entity.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly IMapperProvider _mapperProvider;
    private readonly DbSet<User> _users;

    public UserRepository(IApplicationContext context, IMapperProvider mapperProvider)
    {
        _users = context.Users ?? throw new ArgumentNullException(nameof(context));
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
    }

    /// <inheritdoc />
    public async Task<User?> GetEntityAsync(Guid id, CancellationToken cancellationToken = default)
        => await _users
            .FindAsync([$"{DocumentType.UserDocument}|{id}"], cancellationToken);

    /// <inheritdoc />
    public Task<T?> GetAsync<T>(Guid id, CancellationToken cancellationToken = default)
        => _users
            .Where(x => x.Id == $"{DocumentType.UserDocument}|{id}")
            .ProjectTo<T>(_mapperProvider)
            .SingleOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        var result = await _users
            .AddAsync(user, cancellationToken);

        return result.Entity;
    }
}
