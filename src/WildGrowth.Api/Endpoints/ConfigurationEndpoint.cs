using WildGrowth.Application;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Queries;
using WildGrowth.Configuration.Constants;
using WildGrowth.Constants;
using WildGrowth.Endpoints.Abstractions;
using WildGrowth.Endpoints.Handlers;

namespace WildGrowth.Endpoints;

/// <summary>
///     Endpoint for configuration related operations.
/// </summary>
public class ConfigurationEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var configs = endpoints
            .MapGroup(RoutesSegments.Configuration)
            .RequireAuthorization();

        configs
            .MapGet(
                $"/{RoutesSegments.Raids}",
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
            .RequiredPermissions(Permissions.ConfigRaids)
            .Validate<GetRaidsConfigurationQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetRaidsConfigurationQuery))
            .WithSummary("Retrieve raids configuration.")
            .WithDescription("Retrieve the list of the known raids with their configuration.");

        configs
            .MapGet(
                $"/{RoutesSegments.Classes}",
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
            .RequiredPermissions(Permissions.ConfigClasses)
            .Validate<GetClassesConfigurationQuery>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(GetClassesConfigurationQuery))
            .WithSummary("Retrieve classes configuration.")
            .WithDescription("Retrieve the list of the known classes with their configuration.");
    }
}
