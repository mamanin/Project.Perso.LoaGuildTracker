using WildGrowth.AccessManagement.Types;
using WildGrowth.Application.Commands;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Queries;
using WildGrowth.Constants;
using WildGrowth.Core.Mediator.Buses;
using WildGrowth.Core.Mediator.Models;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Endpoints.Abstractions;
using WildGrowth.Endpoints.Handlers;

namespace WildGrowth.Endpoints;

/// <summary>
///     Endpoint for <see cref="Guild"/> related operations.
/// </summary>
public class GuildEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var guilds = endpoints
            .MapGroup("guilds")
            .WithTags("Guilds")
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
                    var result = await bus.InvokeAsync<GetGuildsQuery, Dictionary<Guid, string>>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Authorize(ActionType.List, Permissions.Guild)
            .Validate<GetGuildsQuery>()
            .Produces<Dictionary<Guid, string>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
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
                    var result = await bus.InvokeAsync<GetGuildQuery, GuildResponse>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .Authorize(Permissions.Guild)
            .Validate<GetGuildQuery>()
            .Produces<GuildResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(GetGuildQuery))
            .WithSummary("Get guild.")
            .WithDescription("Get a guild with the given identifier.");

        guilds
            .MapGet(
                "/{GuildId:guid}/code",
                async (
                    [AsParameters] GetGuildSharedCodeQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<GetGuildSharedCodeQuery, GuildSharedCodeResponse>(
                        query,
                        cancellationToken
                    );

                    return Results.Created(string.Empty, result);
                })
            .Authorize(Permissions.GuildCode)
            .Validate<GetGuildSharedCodeQuery>()
            .Produces<GuildSharedCodeResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(GetGuildSharedCodeQuery))
            .WithSummary("Get guild shared code.")
            .WithDescription("Get a guild shared code with the given identifier.");

        guilds
            .MapGet(
                "/{GuildId:guid}/characters",
                async (
                    [AsParameters] GetUserCharactersByGuildQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<GetUserCharactersByGuildQuery, Dictionary<Guid, string>>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Authorize(ActionType.List, Permissions.GuildCharacter)
            .Validate<GetUserCharactersByGuildQuery>()
            .Produces<Dictionary<Guid, string>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(GetUserCharactersByGuildQuery))
            .WithSummary("Get character in guild.")
            .WithDescription("Get characters of the authenticated user with the given guild identifier.");

        guilds
            .MapGet(
                "/{GuildId:guid}/trackers",
                async (
                    [AsParameters] GetTrackersByGuildQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<GetTrackersByGuildQuery, IEnumerable<UserTrackerResponse>>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .Authorize(ActionType.List, Permissions.GuildTracker)
            .Validate<GetTrackersByGuildQuery>()
            .Produces<IEnumerable<UserTrackerResponse>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(GetTrackersByGuildQuery))
            .WithSummary("Get trackers.")
            .WithDescription("Get characters tracker with the given guild identifier.");

        guilds
            .MapGet(
                "/{GuildId:guid}/pubsub/token",
                async (
                    [AsParameters] GetGuildPubSubTokenQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<GetGuildPubSubTokenQuery, PubSubConnexionResponse>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Authorize(Permissions.GuildPubSubToken)
            .Validate<GetGuildPubSubTokenQuery>()
            .Produces<PubSubConnexionResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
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
                    var result = await bus.InvokeAsync<CreateGuildCommand, GuildResponse>(
                        command,
                        cancellationToken
                    );

                    return Results.Created(string.Empty, result);
                })
            .InjectObjectId()
            .Authorize(Permissions.Guild)
            .Validate<CreateGuildCommand>()
            .Produces<GuildResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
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
                    var result = await bus.InvokeAsync<RegisterToGuildCommand, GuildResponse>(
                        command,
                        cancellationToken
                    );

                    return Results.Created(string.Empty, result);
                })
            .InjectObjectId()
            .Authorize(Permissions.GuildRegister)
            .Validate<RegisterToGuildCommand>()
            .Produces<GuildResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(RegisterToGuildCommand))
            .WithSummary("Register to guild.")
            .WithDescription("Register the authenticated user to the given guild.");

        guilds
            .MapPost(
                "/{GuildId:guid}/code",
                async (
                    [AsParameters] RefreshGuildSharedCodeCommand query,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    await bus.InvokeAsync<RefreshGuildSharedCodeCommand, Unit>(
                        query,
                        cancellationToken
                    );

                    return Results.Created();
                })
            .Authorize(Permissions.GuildCode)
            .Validate<RefreshGuildSharedCodeCommand>()
            .Produces(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(RefreshGuildSharedCodeCommand))
            .WithSummary("Refresh guild shared code.")
            .WithDescription("Refresh a guild shared code for the given identifier.");

        guilds
            .MapPost(
                "/{GuildId:guid}/register",
                async (
                    [AsParameters] RegisterCharacterToGuildCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    await bus.InvokeAsync<RegisterCharacterToGuildCommand, Unit>(
                        command,
                        cancellationToken
                    );

                    return Results.Created();
                })
            .InjectObjectId()
            .Authorize(Permissions.GuildCharacterRegister)
            .Validate<RegisterCharacterToGuildCommand>()
            .Produces(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(RegisterCharacterToGuildCommand))
            .WithSummary("Register character to guild.")
            .WithDescription("Register the given character to the given guild.");

        guilds
            .MapPost(
                "/{GuildId:guid}/events",
                async (
                    [AsParameters] CreateGuildEventCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<CreateGuildEventCommand, EventResponse>(
                        command,
                        cancellationToken
                    );

                    return Results.Created(string.Empty, result);
                })
            .Authorize(Permissions.GuildEvent)
            .Validate<CreateGuildEventCommand>()
            .Produces<EventResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(CreateGuildEventCommand))
            .WithSummary("Create guild event.")
            .WithDescription("Create a new event for the given guild.");

        guilds
            .MapDelete(
                "/{GuildId:guid}/characters/{CharacterId:guid}",
                async (
                    [AsParameters] RemoveCharacterFromGuildCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    await bus.InvokeAsync<RemoveCharacterFromGuildCommand, Unit>(
                        command,
                        cancellationToken
                    );

                    return Results.Ok();
                })
            .InjectObjectId()
            .Authorize(Permissions.GuildCharacter)
            .Validate<RemoveCharacterFromGuildCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(RemoveCharacterFromGuildCommand))
            .WithSummary("Remove character from guild.")
            .WithDescription("Remove the given character from the given guild.");
    }
}
