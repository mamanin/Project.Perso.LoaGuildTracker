using WildGrowth.AccessManagement.Types;
using WildGrowth.Application;
using WildGrowth.Application.Commands;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Queries;
using WildGrowth.Configuration.Constants;
using WildGrowth.Constants;
using WildGrowth.Endpoints.Abstractions;
using WildGrowth.Endpoints.Handlers;

namespace WildGrowth.Endpoints;

/// <summary>
///     Endpoint for character related operations.
/// </summary>
public class GuildEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var guilds = endpoints
            .MapGroup(RoutesSegments.Guilds)
            .RequireAuthorization();

        guilds
            .MapGet(
                string.Empty,
                async (
                    [AsParameters] GetGuildsQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetGuildsQuery, Dictionary<Guid, string>>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .RequiredPermissions(ActionType.List, Permissions.Guild)
            .Validate<GetGuildsQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(GetGuildsQuery))
            .WithSummary("Get all guilds.")
            .WithDescription("Get all the guilds of the authenticated user.");

        guilds
            .MapGet(
                "{GuildId:guid}",
                async (
                    [AsParameters] GetGuildQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetGuildQuery, GuildResponse>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .RequiredPermissions(Permissions.Guild)
            .Validate<GetGuildQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(GetGuildQuery))
            .WithSummary("Get guild.")
            .WithDescription("Get a guild with the given identifier.");

        guilds
            .MapGet(
                $"{{GuildId:guid}}/{RoutesSegments.Code}",
                async (
                    [AsParameters] GetGuildSharedCodeQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetGuildSharedCodeQuery, GuildSharedCodeResponse>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .RequiredPermissions(Permissions.GuildCode)
            .Validate<GetGuildSharedCodeQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(GetGuildSharedCodeQuery))
            .WithSummary("Get guild shared code.")
            .WithDescription("Get a guild shared code with the given identifier.");

        guilds
            .MapGet(
                $"{{GuildId:guid}}/{RoutesSegments.Characters}",
                async (
                    [AsParameters] GetUserCharactersByGuildQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetUserCharactersByGuildQuery, Dictionary<Guid, string>>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .RequiredPermissions(ActionType.List, Permissions.GuildCharacter)
            .Validate<GetUserCharactersByGuildQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetUserCharactersByGuildQuery))
            .WithSummary("Get character in guild.")
            .WithDescription("Get characters of the authenticated user with the given guild identifier.");

        guilds
            .MapGet(
                $"{{GuildId:guid}}/{RoutesSegments.Trackers}",
                async (
                    [AsParameters] GetTrackersByGuildQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetTrackersByGuildQuery, IEnumerable<UserTrackerResponse>>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .RequiredPermissions(ActionType.List, Permissions.GuildTracker)
            .Validate<GetTrackersByGuildQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetTrackersByGuildQuery))
            .WithSummary("Get trackers.")
            .WithDescription("Get characters tracker with the given guild identifier.");

        guilds
            .MapGet(
                $"{{GuildId:guid}}/{RoutesSegments.PubSub}/{RoutesSegments.Token}",
                async (
                    [AsParameters] GetGuildPubSubTokenQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetGuildPubSubTokenQuery, PubSubConnexionResponse>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .RequiredPermissions(Permissions.GuildPubSubToken)
            .Validate<GetGuildPubSubTokenQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetGuildPubSubTokenQuery))
            .WithSummary("Get guild connexion informations.")
            .WithDescription("Get the connexion information to connect to the guild channel with the given guild identifier.");

        guilds
            .MapPost(
                string.Empty,
                async (
                    [AsParameters] CreateGuildCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.SendCommandAsync(
                        command,
                        cancellationToken
                    );

                    return Results.Created(string.Empty, result);
                })
            .InjectObjectId()
            .RequiredPermissions(Permissions.Guild)
            .Validate<CreateGuildCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(CreateGuildCommand))
            .WithSummary("Create guild.")
            .WithDescription("Create a new guild owns by the authenticated user.");

        guilds
            .MapPost(
                $"/{RoutesSegments.Register}",
                async (
                    [AsParameters] RegisterToGuildCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.SendCommandAsync(
                        command,
                        cancellationToken
                    );

                    return Results.Created(string.Empty, result);
                })
            .InjectObjectId()
            .RequiredPermissions(Permissions.GuildRegister)
            .Validate<RegisterToGuildCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(RegisterToGuildCommand))
            .WithSummary("Register to guild.")
            .WithDescription("Register the authenticated user to the given guild.");

        guilds
            .MapPost(
                $"{{GuildId:guid}}/{RoutesSegments.Register}",
                async (
                    [AsParameters] RegisterCharacterToGuildCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    await bus.SendCommandAsync(
                        command,
                        cancellationToken
                    );

                    return Results.Created();
                })
            .InjectObjectId()
            .RequiredPermissions(Permissions.GuildCharacterRegister)
            .Validate<RegisterCharacterToGuildCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(RegisterCharacterToGuildCommand))
            .WithSummary("Register character to guild.")
            .WithDescription("Register the given character to the given guild.");

        guilds
            .MapDelete(
                $"{{GuildId:guid}}/{RoutesSegments.Characters}/{{CharacterId:guid}}",
                async (
                    [AsParameters] RemoveCharacterFromGuildCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    await bus.SendCommandAsync(
                        command,
                        cancellationToken
                    );

                    return Results.Ok();
                })
            .InjectObjectId()
            .RequiredPermissions(Permissions.GuildCharacter)
            .Validate<RemoveCharacterFromGuildCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(RemoveCharacterFromGuildCommand))
            .WithSummary("Remove character from guild.")
            .WithDescription("Remove the given character from the given guild.");
    }
}
