using FluentValidation;
using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.Application.Models.Exceptions;
using WildGrowth.BusinessEvents;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Constants;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;
using WildGrowth.Services;

namespace WildGrowth.Application.Behaviors;

/// <summary>
///     Behavior for handling Discord envelope commands and publishing results as notifications.
/// </summary>
/// <typeparam name="TCommand"></typeparam>
/// <typeparam name="TResult"></typeparam>
public class DiscordEnvelopeBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IDiscordEnvelopeCommand<TResult>
    where TResult : DiscordResult
{
    private readonly IEventNotificationSenderService _eventNotificationSenderService;

    public DiscordEnvelopeBehavior(IEventNotificationSenderService eventNotificationSenderService)
    {
        _eventNotificationSenderService = eventNotificationSenderService ?? throw new ArgumentNullException(nameof(eventNotificationSenderService));
    }

    /// <inheritdoc />
    protected override async ValueTask AfterAsync(TCommand request, TResult result, CancellationToken cancellationToken = default)
        => await _eventNotificationSenderService.SendMessageAsync(
            DiscordEnvelopeBusinessEvent.Create(request.DiscordMetadata.GetMetadata(), request.UserMetadata.GetMetadata(), result),
            cancellationToken
        );

    /// <inheritdoc />
    protected override async ValueTask OnErrorAsync(TCommand request, Exception exception, CancellationToken cancellationToken = default)
        => await _eventNotificationSenderService.SendMessageAsync(
            exception switch
            {
                DiscordException de => DiscordEnvelopeBusinessEvent.CreateFromErrorCode(
                    request.DiscordMetadata.GetMetadata(),
                    request.UserMetadata.GetMetadata(),
                    de.ErrorCode
                ),
                ValidationException => DiscordEnvelopeBusinessEvent.CreateFromErrorCode(
                    request.DiscordMetadata.GetMetadata(),
                    request.UserMetadata.GetMetadata(),
                    DiscordErrorCodes.InvalidArgument
                ),
                _ => DiscordEnvelopeBusinessEvent.CreateFromErrorCode(
                    request.DiscordMetadata.GetMetadata(),
                    request.UserMetadata.GetMetadata(),
                    DiscordErrorCodes.InternalServerError
                )
            },
            cancellationToken
        );
}
