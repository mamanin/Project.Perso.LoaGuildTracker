using WildGrowth.Application.Commands.Abstractions;
using WildGrowth.BusinessEvents.Objects;
using WildGrowth.Core.Mediator.Behaviors.Abstractions;

namespace WildGrowth.Application.Behaviors;

public class DiscordAccessManagementBehavior<TCommand, TResult> : PipelineBehavior<TCommand, TResult>
    where TCommand : IDiscordEnvelopeCommand<TResult>
    where TResult : DiscordResult
{
    protected override ValueTask BeforeAsync(TCommand request, CancellationToken cancellationToken = default)
    {
        //TODO: implement access management
        var pseudo = request.UserMetadata.UserName;
        Console.WriteLine(pseudo);
        return base.BeforeAsync(request, cancellationToken);
    }
}
