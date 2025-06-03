using WildGrowth.Core.Mediator;
using WildGrowth.Core.Mediator.Abstractions;
using WildGrowth.Domain.Entities.AppData;
using WildGrowth.Domain.Events;
using WildGrowth.Repositories.AppData;

namespace WildGrowth.Application.Handlers;

/// <summary>
///     Handler for <see cref="UserCreatedEvent" />.
/// </summary>
public class UserCreatedEventHandler : INotificationHandler<UserCreatedEvent>
{
    private readonly IUserPreferencesRepository _userPreferencesRepository;

    public UserCreatedEventHandler(IUserPreferencesRepository userPreferencesRepository)
    {
        _userPreferencesRepository = userPreferencesRepository ?? throw new ArgumentNullException(nameof(userPreferencesRepository));
    }

    /// <inheritdoc />
    public Task HandleAsync(UserCreatedEvent notification, CancellationToken cancellationToken = default)
        => _userPreferencesRepository.CreateAsync(
            UserPreferences.Create(notification.UserId),
            cancellationToken
        );
}
