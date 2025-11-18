using WildGrowth.Application.Commands;
using WildGrowth.Application.Models.Responses;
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
            .WithTags("Users")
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
            .Produces<UserResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetOrCreateUserCommand))
            .WithSummary("Get or create user.")
            .WithDescription("Get or create if not exist the authenticated user.");

        users
            .MapPut(
                "/preferences/raids",
                async (
                    [AsParameters] UpdateUserRaidPreferencesCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.InvokeAsync<UpdateUserRaidPreferencesCommand, Unit>(
                        command,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Authorize(Permissions.UserPreferencesRaids)
            .Validate<UpdateUserRaidPreferencesCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(UpdateUserRaidPreferencesCommand))
            .WithSummary("Update user raid preferences.")
            .WithDescription("Update the raid preferences of the authenticated user.");
    }
}
