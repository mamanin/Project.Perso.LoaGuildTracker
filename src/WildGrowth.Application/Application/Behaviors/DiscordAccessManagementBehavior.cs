using WildGrowth.AccessManagement.Services;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Constants;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;

namespace WildGrowth.Application.Behaviors;

/// <summary>
///     Behavior for managing access control for <see cref="IDiscordEnvelopeCommand{TResult}"/>.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class DiscordAccessManagementBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IDiscordEnvelopeCommand<TResult>
    where TResult : DiscordResult
{
    private readonly IAuthenticationService _authenticationService;

    public DiscordAccessManagementBehavior(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService ?? throw new ArgumentNullException(nameof(authenticationService));
    }

    /// <inheritdoc />
    protected override async ValueTask BeforeAsync(TCommand request, CancellationToken cancellationToken = default)
    {
        if (!request.EntityRelations.UserRelationId.HasValue)
            throw new DiscordException(DiscordErrorCodes.UnauthorizedAccess);

        var hasAccess = await _authenticationService.HasAccessAsync(
            request.EntityRelations.UserId,
            request.AccessOption.PathBuilder(request.EntityRelations),
            request.AccessOption.Permissions,
            request.AccessOption.Action,
            cancellationToken
        );

        if (!hasAccess)
            throw new DiscordException(DiscordErrorCodes.ForbiddenAccess);
    }
}
