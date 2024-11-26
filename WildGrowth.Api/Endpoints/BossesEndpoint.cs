using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Application.Application.Queries;

namespace WildGrowth.Api.Endpoints;

public class ConfigurationEndpoint : IEndpoint
{
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var config = endpoints.MapGroup("/config");

        config
            .MapGet(
                "/bosses",
                async (
                    [AsParameters] GetBossesConfigurationQuery query
                ) =>
                {
                    await Task.Delay(1);
                    throw new NotImplementedException();
                })
            .WithName("test");
    }
}