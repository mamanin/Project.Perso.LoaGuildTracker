using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Extensions;
using WildGrowth.Application.Application.Queries;
using WildGrowth.Application.Responses;
using WildGrowth.Application.Services;

namespace WildGrowth.Api.Endpoints;

/// <summary>
///     Configuration endpoint.
/// </summary>
public class ConfigurationEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var config = endpoints
            .MapGroup("/config");
        // TODO : enable authentication
        // .RequireAuthorization();

        config
            .MapGet(
                "/raids",
                async (
                    [AsParameters] GetRaidsConfigurationQuery query,
                    IQueryBus bus,
                    CancellationToken cancellationToken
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
            // TODO : enable ADB2C scopes
            // .RequireScope(WildGrowthScopes.ReadConfig)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetRaidsConfigurationQuery))
            .WithSummary("Retrieve raids configuration.")
            .WithDescription("Retrieve the list of the known raids with their configuration.");
    }
}