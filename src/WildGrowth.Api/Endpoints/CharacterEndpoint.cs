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
public class CharacterEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var characters = endpoints
            .MapGroup(RoutesSegments.Characters)
            .RequireAuthorization();

        characters
            .MapGet(
                string.Empty,
                async (
                    [AsParameters] GetCharactersQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetCharactersQuery, IEnumerable<CharacterResponse>>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .RequiredPermissions(ActionType.List, Permissions.Character)
            .Validate<GetCharactersQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetCharactersQuery))
            .WithSummary("Get all characters.")
            .WithDescription("Get all the characters of the authenticated user.");

        characters
            .MapPost(
                string.Empty,
                async (
                    [AsParameters] CreateCharacterCommand command,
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
            .RequiredPermissions(Permissions.Character)
            .Validate<CreateCharacterCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(CreateCharacterCommand))
            .WithSummary("Create character.")
            .WithDescription("Create a new character for the authenticated user.");

        characters
            .MapPut(
                "/{CharacterId:guid}",
                async (
                    [AsParameters] UpdateCharacterCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.SendCommandAsync(
                        command,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .RequiredPermissions(Permissions.Character)
            .Validate<UpdateCharacterCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(UpdateCharacterCommand))
            .WithSummary("Update character.")
            .WithDescription("Update a character of the authenticated user.");

        characters
            .MapPut(
                $"/{{CharacterId:guid}}/{RoutesSegments.Tracker}",
                async (
                    [AsParameters] UpdateCharacterTrackerCommand command,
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
            .RequiredPermissions(Permissions.CharacterTracker)
            .Validate<UpdateCharacterTrackerCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(UpdateCharacterTrackerCommand))
            .WithSummary("Update character tracker.")
            .WithDescription("Update a character tracker of the authenticated user.");
    }
}
