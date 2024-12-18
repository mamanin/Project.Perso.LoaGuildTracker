using System.Reflection;

namespace WildGrowth.Api.Endpoints.Abstractions;

/// <summary>
///     Interface to define an endpoint.
/// </summary>
public interface IEndpoint
{
    /// <summary>
    ///     Register the endpoint to the given <see cref="IEndpointRouteBuilder" />.
    /// </summary>
    /// <param name="endpoints"></param>
    static abstract void Register(IEndpointRouteBuilder endpoints);
}

/// <summary>
///     Extension methods for <see cref="IEndpointRouteBuilder" /> dedicated to <see cref="IEndpoint" /> objects.
/// </summary>
public static class EndpointServiceCollectionExtensions
{
    /// <summary>
    ///     Retrieves all endpoints defined by <see cref="IEndpoint" /> in the current executing assembly and register them automatically to the given.
    ///     <see cref="IEndpointRouteBuilder" />.
    /// </summary>
    /// <param name="endpoints">The endpoint route builder to register endpoints in.</param>
    /// <returns></returns>
    public static IEndpointRouteBuilder MapAllEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // Retrieve all handlers independently of their types and their implementations
        var endpointTypesToRegister = Assembly
            .GetExecutingAssembly()
            .DefinedTypes
            .Where(t =>
                t is { IsClass: true, IsAbstract: false }
                && t.GetInterfaces().Any(i => i == typeof(IEndpoint)))
            .ToList();

        var registerMethodParameters = new object[]
        {
            endpoints
        };
        
        foreach (var endpointType in endpointTypesToRegister)
        {
            var registerMethod = endpointType.GetMethod(
                nameof(IEndpoint.Register),
                BindingFlags.Static | BindingFlags.Public);

            if (registerMethod is null)
                throw new InvalidOperationException(
                    $"The \"{nameof(IEndpoint.Register)}\" method could not be found on the type \"{endpointType.FullName}\".");

            registerMethod.Invoke(null, registerMethodParameters);
        }

        return endpoints;
    }
}
