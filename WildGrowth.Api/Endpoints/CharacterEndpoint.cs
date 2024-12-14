using WildGrowth.Api.Endpoints.Abstractions;
using WildGrowth.Api.Extensions;
using WildGrowth.Application.Application.Commands;
using WildGrowth.Application.Application.Models.Responses;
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
        var config = endpoints
            .MapGroup("/characters");

        //TODO: Add middleware to check userid in token linked to the character

        config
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
            .Validate<CreateCharacterCommand>()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .WithName(nameof(CreateCharacterCommand))
            .WithSummary("Create a new character for the authenticated user.")
            .WithDescription("Retrieve the list of the known raids with their configuration.");
    }
}
