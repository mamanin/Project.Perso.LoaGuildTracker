using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Endpoints.Handlers;
using WildGrowth.Application.Application.Queries;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Providers.Definitions;
using WildGrowth.Application.Services;

namespace WildGrowth.Api.Endpoints;

/// <summary>
///     Endpoint for configuration related operations.
/// </summary>
public class ConfigurationEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var configs = endpoints
            .MapGroup(RoutesPathConstants.Configuration)
            .RequireAuthorization();

        configs
            .MapGet(
                "/raids",
                async (
                    [AsParameters] GetRaidsConfigurationQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetRaidsConfigurationQuery, ConfigurationListResponse<RaidResponse>>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .Validate<GetRaidsConfigurationQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetRaidsConfigurationQuery))
            .WithSummary("Retrieve raids configuration.")
            .WithDescription("Retrieve the list of the known raids with their configuration.");

        configs
            .MapGet(
                "/classes",
                async (
                    [AsParameters] GetClassesConfigurationQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result =
                        await bus.SendQueryAsync<GetClassesConfigurationQuery, ConfigurationListResponse<ClassResponse>>(
                            query,
                            cancellationToken
                        );

                    return Results.Ok(result);
                })
            .Validate<GetClassesConfigurationQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetClassesConfigurationQuery))
            .WithSummary("Retrieve classes configuration.")
            .WithDescription("Retrieve the list of the known classes with their configuration.");
    }
}
