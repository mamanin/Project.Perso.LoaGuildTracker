using WildGrowth.Application;
using WildGrowth.Application.Commands;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Queries;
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
                    var result = await bus.SendCommandAsync(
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

        users
            .MapPost(
                "/preferences/raids",
                async (
                    [AsParameters] GetUserRaidsPreferencesQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.SendQueryAsync<GetUserRaidsPreferencesQuery, UserRaidsPreferencesResponse>(
                        query,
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

        users
            .MapPost(
                "/preferences/characters",
                async (
                    [AsParameters] GetUserCharactersPreferencesQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.SendQueryAsync<GetUserCharactersPreferencesQuery, UserCharactersPreferencesResponse>(
                        query,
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
    }
}
