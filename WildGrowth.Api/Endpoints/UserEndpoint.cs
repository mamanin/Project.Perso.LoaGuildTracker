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
            .MapGet(
                string.Empty,
                async (
                    [AsParameters] GetUserQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetUserQuery, UserResponse>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .InjectOid()
            .Validate<GetUserQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(GetUserQuery))
            .WithSummary("Get user.")
            .WithDescription("Get the authenticated user.");
        
        users
            .MapPost(
                string.Empty,
                async (
                    [AsParameters] CreateUserCommand command,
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
            .InjectOid()
            .Validate<CreateUserCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(CreateUserCommand))
            .WithSummary("Create user.")
            .WithDescription("Create the authenticated user.");
    }
}