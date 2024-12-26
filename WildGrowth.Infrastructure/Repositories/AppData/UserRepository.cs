using Microsoft.EntityFrameworkCore;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Exceptions;
using WildGrowth.Application.Mappers;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Domain.Entities.Abstractions.Types;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Infrastructure.Repositories.AppData;

/// <summary>
///     Repository for the <see cref="User"/> entity.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly DbSet<User> _users;

    public UserRepository(IApplicationContext context)
    {
        _users = context.Users;
    }

    /// <inheritdoc />
    public async Task<UserResponse> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await _users
            .FindAsync([$"{DocumentType.UserDocument}|{userId}"], cancellationToken: cancellationToken);
        
        return user?.MapTo<UserResponse>() ?? throw new NotFoundException(nameof(User), userId);
    }

    /// <inheritdoc />
    public async Task<UserResponse> CreateAsync(User user, CancellationToken cancellationToken)
    {
        var result = await _users
            .AddAsync(user, cancellationToken);

        return result.Entity
            .MapTo<UserResponse>();
    }
}