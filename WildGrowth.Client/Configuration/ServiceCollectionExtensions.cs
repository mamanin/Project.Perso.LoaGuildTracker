using FluentValidation;
using WildGrowth.Application;
using WildGrowth.Infrastructure.Configurations;

namespace WildGrowth.Client.Configurations;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var applicationAssembly = typeof(ApplicationTargetAssembly).Assembly;
        
        // Add endpoints API explorer
        services.AddEndpointsApiExplorer();

        // Add API documentation
        services.AddOpenApi("spec");
        services.AddSwaggerGen();
        
        // Request context for user informations and others
        services.AddHttpContextAccessor();

        // Validators
        services.AddValidatorsFromAssembly(applicationAssembly);
        
        // Add handling buses
        services.AddHandlingBuses(applicationAssembly);
        
        // Add authentication
        services.AddAuthorization();
        
        // Add Health checks
        services.AddApplicationHealthChecks();

        return services;
    }
}