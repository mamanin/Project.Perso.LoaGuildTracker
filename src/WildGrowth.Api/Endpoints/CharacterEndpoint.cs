using WildGrowth.AccessManagement.Models;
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
///     Endpoint for <see cref="Character"/> related operations.
/// </summary>
public class CharacterEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var characters = endpoints
            .MapGroup("characters")
            .WithTags("Characters")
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
                    var result = await bus.InvokeAsync<GetCharactersQuery, IEnumerable<CharacterResponse>>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Authorize(ActionType.List, Permissions.Character)
            .Validate<GetCharactersQuery>()
            .Produces<IEnumerable<CharacterResponse>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(GetCharactersQuery))
            .WithSummary("Get all characters.")
            .WithDescription("Get all the characters of the authenticated user.");

        characters
            .MapGet(
                "/trackers",
                async (
                    [AsParameters] GetTrackerQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<GetTrackerQuery, UserTrackerResponse>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Authorize(ActionType.List, Permissions.CharacterTracker)
            .Validate<GetTrackerQuery>()
            .Produces<UserTrackerResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(GetTrackerQuery))
            .WithSummary("Get characters tracker.")
            .WithDescription("Get the characters tracker of the authenticated user.");

        characters
            .MapGet(
                "/preferences/trackers",
                async (
                    [AsParameters] GetTrackerResetPreferencesQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<GetTrackerResetPreferencesQuery, UserTrackerResponse>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Authorize(ActionType.List, Permissions.CharacterPreferencesTracker)
            .Validate<GetTrackerResetPreferencesQuery>()
            .Produces<UserTrackerResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(GetTrackerResetPreferencesQuery))
            .WithSummary("Get characters preferences tracker.")
            .WithDescription("Get the characters preferences tracker of the authenticated user.");

        characters
            .MapPost(
                string.Empty,
                async (
                    [AsParameters] CreateCharacterCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<CreateCharacterCommand, CharacterResponse>(
                        command,
                        cancellationToken
                    );

                    return Results.CreatedAtRoute(
                        nameof(GetCharactersQuery),
                        new
                        {
                            CharacterId = result.Id
                        },
                        result
                    );
                })
            .InjectObjectId()
            .Authorize(Permissions.Character)
            .Validate<CreateCharacterCommand>()
            .Produces<CharacterResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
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
                    var result = await bus.InvokeAsync<UpdateCharacterCommand, CharacterResponse>(
                        command,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .Authorize(Permissions.Character)
            .Validate<UpdateCharacterCommand>()
            .Produces<CharacterResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(UpdateCharacterCommand))
            .WithSummary("Update character.")
            .WithDescription("Update a character of the authenticated user.");

        characters
            .MapPut(
                "/{CharacterId:guid}/tracker",
                async (
                    [AsParameters] UpdateCharacterTrackerCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    await bus.InvokeAsync<UpdateCharacterTrackerCommand, Unit>(
                        command,
                        cancellationToken
                    );

                    return Results.Ok();
                })
            .Authorize(Permissions.CharacterTracker)
            .Validate<UpdateCharacterTrackerCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(UpdateCharacterTrackerCommand))
            .WithSummary("Update character tracker.")
            .WithDescription("Update a character tracker of the authenticated user.");

        characters
            .MapPut(
                "/{CharacterId:guid}/preferences/tracker",
                async (
                    [AsParameters] UpdateCharacterResetTrackerCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    await bus.InvokeAsync<UpdateCharacterResetTrackerCommand, Unit>(
                        command,
                        cancellationToken
                    );

                    return Results.Ok();
                })
            .Authorize(Permissions.CharacterPreferencesTracker)
            .Validate<UpdateCharacterResetTrackerCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(UpdateCharacterResetTrackerCommand))
            .WithSummary("Update character preferences tracker.")
            .WithDescription("Update a character preferences tracker of the authenticated user.");
    }
}
