using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Endpoints.Handlers;
using WildGrowth.Application.Application.Commands;
using WildGrowth.Application.Providers.Definitions;
using WildGrowth.Application.Services;

namespace WildGrowth.Api.Endpoints;

/// <summary>
///     Endpoint for character related operations.
/// </summary>
public class CharacterEndpoint : IEndpoint
{
    /// <inheritdoc />
    public static void Register(IEndpointRouteBuilder endpoints)
    {
        var characters = endpoints
            .MapGroup(RoutesPathConstants.Characters)
            .RequireAuthorization();

        characters
            .MapGet(
                "/{characterId:guid}",
                async (
                    [AsParameters] Guid characterId,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    await Task.Delay(1, cancellationToken);
                    return Task.CompletedTask;
                })
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName("Test")
            .WithSummary("Test")
            .WithDescription("Test");

        characters
            .MapPost(
                string.Empty,
                async (
                    [AsParameters] CreateCharacterCommand command,
                    ICommandBus bus,
                    CancellationToken cancellationToken = default
                ) =>
                {
                    var result = await bus.SendCommandAsync(
                        command,
                        cancellationToken
                    );

                    return Results.Created(string.Empty, result);
                })
            .InjectOid()
            .Validate<CreateCharacterCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(CreateCharacterCommand))
            .WithSummary("Create a new character for the authenticated user.")
            .WithDescription("Retrieve the list of the known raids with their configuration.");
    }
}
