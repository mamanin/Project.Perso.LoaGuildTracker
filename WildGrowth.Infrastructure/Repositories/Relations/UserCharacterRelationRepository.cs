using Azure.Data.Tables;
using Microsoft.Extensions.Options;
using WildGrowth.Application.Repositories.Relations;
using WildGrowth.Domain.Entities.Relations;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Repositories.Relations.Abstrations;

namespace WildGrowth.Infrastructure.Repositories.Relations;

/// <summary>
///     Represents a repository for a <see cref="UserCharacterRelation"/>.
/// </summary>
public class UserCharacterRelationRepository : TableStorageRepository<UserCharacterRelation>, IUserCharacterRelationRepository
{
    public UserCharacterRelationRepository(IOptions<TableStorageOptions> options, TableServiceClient serviceClient)
        : base(options.Value.UserCharacterTableName, serviceClient) { }

    /// <inheritdoc />
    public new async Task CreateAsync(UserCharacterRelation userCharacter, CancellationToken cancellationToken = default)
        => await base.CreateAsync(userCharacter, cancellationToken);
}
