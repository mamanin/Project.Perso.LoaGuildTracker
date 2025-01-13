using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Endpoints.Handlers;
using WildGrowth.Application.Application.Commands;
using WildGrowth.Application.Application.Queries;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Providers.Definitions;
using WildGrowth.Application.Services;

namespace WildGrowth.Api.Endpoints;

public class UserEndpoint : IEndpoint
{
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var users = endpoints
            .MapGroup(RoutesPathConstants.Users)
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
                    var result =
                        await bus.SendCommandAsync(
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
    }
}
