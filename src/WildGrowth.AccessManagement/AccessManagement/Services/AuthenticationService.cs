using WildGrowth.AccessManagement.Types;

namespace WildGrowth.AccessManagement.Services;

public interface IAuthenticationService
{
    Task<bool> HasAccessAsync(Guid userId, string resource, string[] permissions, ActionType actionType, CancellationToken cancellationToken);
}

public class AuthenticationService : IAuthenticationService
{
    public Task<bool> HasAccessAsync(Guid userId, string resource, string[] permissions, ActionType actionType, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
