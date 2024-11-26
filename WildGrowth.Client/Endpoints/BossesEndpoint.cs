using WildGrowth.Client.Endpoints.Abstractions;

namespace WildGrowth.Client.Endpoints;

public class BossesEndpoint : IEndpoint
{
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var bosses = endpoints.MapGroup("/bosses");

        bosses
            .MapGet(
                string.Empty,
                async (
                ) =>
                {
                    await Task.Delay(1);
                    throw new NotImplementedException();
                })
            .WithName("test");
    }
}