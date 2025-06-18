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
///     Endpoint for <see cref="User"/> related operations.
/// </summary>
public class UserEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var users = endpoints
            .MapGroup("users")
            .RequireAuthorization();

        users
            .MapPost(
                "/me",
                async (
                    [AsParameters] GetOrCreateUserCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<GetOrCreateUserCommand, UserResponse>(
                        command,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Validate<GetOrCreateUserCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetOrCreateUserCommand))
            .WithSummary("Get or create user.")
            .WithDescription("Get or create if not exist the authenticated user.");

        // users
        //     .MapGet(
        //         "/preferences/raids",
        //         async (
        //             [AsParameters] GetUserRaidsPreferencesQuery query,
        //             IQueryBus bus,
        //             CancellationToken cancellationToken = default
        //         ) =>
        //         {
        //             var result = await bus.InvokeAsync<GetUserRaidsPreferencesQuery, UserRaidsPreferencesResponse>(
        //                 query,
        //                 cancellationToken
        //             );
        //
        //             return Results.Ok(result);
        //         })
        //     .Authorize(Permissions.UserPreferences)
        //     .InjectObjectId()
        //     .Validate<GetUserRaidsPreferencesQuery>()
        //     .Produces(StatusCodes.Status200OK)
        //     .ProducesProblem(StatusCodes.Status401Unauthorized)
        //     .ProducesProblem(StatusCodes.Status403Forbidden)
        //     .ProducesProblem(StatusCodes.Status404NotFound)
        //     .WithName(nameof(GetUserRaidsPreferencesQuery))
        //     .WithSummary("Get user raids preferences.")
        //     .WithDescription("Get the raids preferences of the authenticated user.");

        // users
        //     .MapGet(
        //         "/preferences/characters",
        //         async (
        //             [AsParameters] GetUserCharactersPreferencesQuery query,
        //             IQueryBus bus,
        //             CancellationToken cancellationToken = default
        //         ) =>
        //         {
        //             var result = await bus.InvokeAsync<GetUserCharactersPreferencesQuery, UserCharactersPreferencesResponse>(
        //                 query,
        //                 cancellationToken
        //             );
        //
        //             return Results.Ok(result);
        //         })
        //     .Authorize(Permissions.UserPreferences)
        //     .InjectObjectId()
        //     .Validate<GetUserCharactersPreferencesQuery>()
        //     .Produces(StatusCodes.Status200OK)
        //     .ProducesProblem(StatusCodes.Status401Unauthorized)
        //     .ProducesProblem(StatusCodes.Status404NotFound)
        //     .ProducesProblem(StatusCodes.Status403Forbidden)
        //     .WithName(nameof(GetUserCharactersPreferencesQuery))
        //     .WithSummary("Get user characters preferences.")
        //     .WithDescription("Get the characters preferences of the authenticated user.");

        // users
        //     .MapPut(
        //         "/preferences/raids/{RaidType}",
        //         async (
        //             [AsParameters] UpdateUserRaidsPreferencesCommand command,
        //             ICommandBus bus,
        //             CancellationToken cancellationToken = default
        //         ) =>
        //         {
        //             var result = await bus.InvokeAsync<UpdateUserRaidsPreferencesCommand, Unit>(
        //                 command,
        //                 cancellationToken
        //             );
        //
        //             return Results.Ok(result);
        //         })
        //     .Authorize(Permissions.UserPreferences)
        //     .InjectObjectId()
        //     .Validate<UpdateUserRaidsPreferencesCommand>()
        //     .Produces(StatusCodes.Status200OK)
        //     .ProducesProblem(StatusCodes.Status403Forbidden)
        //     .ProducesProblem(StatusCodes.Status401Unauthorized)
        //     .WithName(nameof(UpdateUserRaidsPreferencesCommand))
        //     .WithSummary("Update user raid preferences.")
        //     .WithDescription("Update the raid preferences of the authenticated user.");

        // users
        //     .MapPut(
        //         "/preferences/characters",
        //         async (
        //             [AsParameters] UpdateUserCharactersPreferencesCommand command,
        //             ICommandBus bus,
        //             CancellationToken cancellationToken = default
        //         ) =>
        //         {
        //             var result = await bus.InvokeAsync<UpdateUserCharactersPreferencesCommand, Unit>(
        //                 command,
        //                 cancellationToken
        //             );
        //
        //             return Results.Ok(result);
        //         })
        //     .Authorize(Permissions.UserPreferences)
        //     .InjectObjectId()
        //     .Validate<UpdateUserCharactersPreferencesCommand>()
        //     .Produces(StatusCodes.Status200OK)
        //     .ProducesProblem(StatusCodes.Status403Forbidden)
        //     .ProducesProblem(StatusCodes.Status401Unauthorized)
        //     .WithName(nameof(UpdateUserCharactersPreferencesCommand))
        //     .WithSummary("Update user characters preferences.")
        //     .WithDescription("Update the characters preferences of the authenticated user.");
    }
}
