using WildGrowth.AccessManagement.Types;
using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Endpoints.Handlers;
using WildGrowth.Application.Application;
using WildGrowth.Application.Application.Commands;
using WildGrowth.Application.Application.Models.Responses;
using WildGrowth.Application.Application.Queries;
using WildGrowth.Application.Constants;

namespace WildGrowth.Api.Endpoints;

/// <summary>
///     Endpoint for character related operations.
/// </summary>
public class GuildEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var guilds = endpoints
            .MapGroup(RoutesPath.Guilds)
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
                "{GuildId:guid}/code",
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
                "{GuildId:guid}/characters",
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
            .Validate<GetUserCharactersByGuildQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetUserCharactersByGuildQuery))
            .WithSummary("Get character in guild.")
            .WithDescription("Get characters of the authenticated user with the given guild identifier.");

        guilds
            .MapGet(
                "{GuildId:guid}/trackers",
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
            .ValidatePermissions(ActionType.List, "dsqd", "dsqd", "dsqd", "dsqd")
            .ValidatePermissions("dsqdsqdd", "ddsqdsqd", "dsdsqdqd", "dsdsqdqd")
            .Validate<GetTrackersByGuildQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetTrackersByGuildQuery))
            .WithSummary("Get trackers.")
            .WithDescription("Get characters tracker with the given guild identifier.");

        guilds
            .MapGet(
                "{GuildId:guid}/pubsub/token",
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
            .Validate<CreateGuildCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(CreateGuildCommand))
            .WithSummary("Create guild.")
            .WithDescription("Create a new guild owns by the authenticated user.");

        guilds
            .MapPost(
                "/register",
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
                "{GuildId:guid}/register",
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
                "{GuildId:guid}/characters/{CharacterId:guid}",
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
            .Validate<RemoveCharacterFromGuildCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(RemoveCharacterFromGuildCommand))
            .WithSummary("Remove character from guild.")
            .WithDescription("Remove the given character from the given guild.");
    }
}
