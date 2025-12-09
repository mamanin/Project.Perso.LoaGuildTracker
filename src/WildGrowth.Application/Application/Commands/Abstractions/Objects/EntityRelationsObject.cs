using FluentValidation;
using WildGrowth.Domain.Entities.AppData;

namespace WildGrowth.Application.Commands.Abstractions.Objects;

/// <summary>
///     Discord relations for handling the <see cref="IDiscordEnvelopeCommand{TResult}" />.
/// </summary>
public class EntityRelationsObject
{
    /// <summary>
    ///     Scopes of the entity relations.
    /// </summary>
    public IEnumerable<string> Scopes { get; init; } = DiscordScopes.Default;

    /// <summary>
    ///     Identifier of the <see cref="User"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException"></exception>
    public Guid UserId => UserRelationId ?? throw new InvalidOperationException(nameof(@EntityRelationsObject.UserId));

    /// <summary>
    ///     Shadow property for the <see cref="UserId"/>.
    /// </summary>
    public Guid? UserRelationId { get; private set; }

    /// <summary>
    ///     Identifier of the <see cref="Guild"/>
    /// </summary>
    /// <exception cref="InvalidOperationException"></exception>
    public Guid GuildId => GuildRelationId ?? throw new InvalidOperationException(nameof(@EntityRelationsObject.GuildId));

    /// <summary>
    ///     Shadow property for the <see cref="GuildId"/>.
    /// </summary>
    public Guid? GuildRelationId { get; private set; }

    /// <summary>
    ///     Injects the entity IDs.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="guildId"></param>
    public void InjectIds(Guid? userId, Guid? guildId)
    {
        UserRelationId = userId;
        GuildRelationId = guildId;
    }
}

/// <summary>
///     List of Discord scopes for the <see cref="EntityRelationsObject"/>.
/// </summary>
public static class DiscordScopes
{
    /// <summary>
    ///     User scope.
    /// </summary>
    public const string User = nameof(User);

    /// <summary>
    ///     Guild scope.
    /// </summary>
    public const string Guild = nameof(Guild);

    /// <summary>
    ///     Default scopes.
    /// </summary>
    /// <remarks>Includes all scopes.</remarks>
    public static readonly IEnumerable<string> Default = [User, Guild];
}

/// <summary>
///     Validator for the <see cref="EntityRelationsObject"/>.
/// </summary>
public class EntityRelationsObjectValidator : AbstractValidator<EntityRelationsObject>
{
    public EntityRelationsObjectValidator()
    {
        When(
            x => x.Scopes.Contains(DiscordScopes.User),
            () =>
            {
                RuleFor(x => x.UserRelationId)
                    .NotEmpty();
            }
        );

        When(
            x => x.Scopes.Contains(DiscordScopes.Guild),
            () =>
            {
                RuleFor(x => x.GuildRelationId)
                    .NotEmpty();
            }
        );
    }
}
