using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Endpoints.Handlers;
using WildGrowth.Application.Application.Commands;
using WildGrowth.Application.Application.Queries;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Providers.Definitions;
using WildGrowth.Application.Services;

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
            .MapGroup(RoutesPathConstants.Guilds)
            .RequireAuthorization();

        guilds
            .MapGet(
                "{guildId:guid}",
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
                    RegisterToGuildCommand command,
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
                "{guildId:guid}/register/{characterId:guid}",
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
    }
}
