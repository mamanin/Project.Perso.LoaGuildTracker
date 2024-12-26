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
                    [AsParameters] GetObjectQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetObjectQuery, UserResponse>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .InjectObjectId()
            .Validate<GetObjectQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .WithName(nameof(GetObjectQuery))
            .WithSummary("Get user.")
            .WithDescription("Get the authenticated user.");
        
        users
            .MapPost(
                string.Empty,
                async (
                    [AsParameters] CreateObjectCommand command,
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
            .Validate<CreateObjectCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(CreateObjectCommand))
            .WithSummary("Create user.")
            .WithDescription("Create the authenticated user.");
    }
}