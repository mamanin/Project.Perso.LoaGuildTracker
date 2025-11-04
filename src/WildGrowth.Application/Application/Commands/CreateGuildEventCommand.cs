using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WildGrowth.Application.Models.Requests;
using WildGrowth.Application.Models.Requests.Abstractions;
using WildGrowth.Application.Models.Responses;
using WildGrowth.Core.Mapper;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Core.Mediator;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Commands;

/// <summary>
///     Command to create a guild event.
/// </summary>
public class CreateGuildEventCommand : InjectableClaimRequest, ICommand<EventResponse>
{
    [FromRoute(Name = nameof(GuildId))]
    public required Guid GuildId { get; init; }

    [FromBody]
    public required CreateGuildEventRequest Body { get; init; }
}

/// <summary>
///     Validator for the <see cref="CreateGuildEventCommand"/>.
/// </summary>
public class CreateGuildEventCommandValidator : AbstractValidator<CreateGuildEventCommand>
{
    public CreateGuildEventCommandValidator(
        InjectableClaimRequestValidator injectableClaimRequestValidator,
        CreateGuildEventRequestValidator createGuildEventRequestValidator)
    {
        Include(injectableClaimRequestValidator);

        RuleFor(x => x.GuildId)
            .NotEmpty();

        RuleFor(x => x.Body)
            .SetValidator(createGuildEventRequestValidator);
    }
}

/// <summary>
///     Handler for the <see cref="CreateGuildEventCommand"/>.
/// </summary>
public class CreateGuildEventCommandHandler : ICommandHandler<CreateGuildEventCommand, EventResponse>
{
    private readonly IMapperProvider _mapperProvider;
    private readonly IEventRepository _eventRepository;

    public CreateGuildEventCommandHandler(IMapperProvider mapperProvider, IEventRepository eventRepository)
    {
        _mapperProvider = mapperProvider ?? throw new ArgumentNullException(nameof(mapperProvider));
        _eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
    }

    /// <inheritdoc />
    public async Task<EventResponse> HandleAsync(CreateGuildEventCommand command, CancellationToken cancellationToken = default)
    {
        var @event = await _eventRepository.CreateAsync(
            Event.Create(
                command.GuildId,
                command.Body.Title,
                command.Body.Description,
                command.Body.Date,
                command.UserId
            ),
            cancellationToken
        );

        return @event
            .MapTo<EventResponse>(_mapperProvider);
    }
}
