using WildGrowth.Application.Models.Responses;
using WildGrowth.Application.Queries;
using WildGrowth.Constants;
using WildGrowth.Core.Mediator.Buses;
using WildGrowth.Domain.Entities.Configurations.Abstractions;
using WildGrowth.Endpoints.Abstractions;
using WildGrowth.Endpoints.Handlers;

namespace WildGrowth.Endpoints;

/// <summary>
///     Endpoint for <see cref="ConfigurationDocumentEntity"/> related operations.
/// </summary>
public class ConfigurationEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var configs = endpoints
            .MapGroup("configs")
            .WithTags("Configurations")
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
                    var result = await bus.InvokeAsync<GetRaidsConfigurationQuery, ConfigurationListResponse<RaidResponse>>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .Authorize(Permissions.ConfigRaids)
            .Validate<GetRaidsConfigurationQuery>()
            .Produces<ConfigurationListResponse<RaidResponse>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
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
                    var result = await bus.InvokeAsync<GetClassesConfigurationQuery, ConfigurationListResponse<ClassResponse>>(
                        query,
                        cancellationToken
                    );

                    return Results.Ok(result);
                })
            .Authorize(Permissions.ConfigClasses)
            .Validate<GetClassesConfigurationQuery>()
            .Produces<ConfigurationListResponse<ClassResponse>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .WithName(nameof(GetClassesConfigurationQuery))
            .WithSummary("Retrieve classes configuration.")
            .WithDescription("Retrieve the list of the known classes with their configuration.");
    }
}
