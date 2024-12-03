using FluentValidation;
using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WildGrowth.Application;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Services;
using WildGrowth.Infrastructure.Application;
using WildGrowth.Infrastructure.Configuration;
using WildGrowth.Infrastructure.Infrastructure;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Persistence;
using WildGrowth.Infrastructure.Services;

namespace WildGrowth.Api.Configuration;

/// <summary>
///     Service collection extensions for application purpose
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Set up the services to let the application running as intended
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        var applicationAssembly = typeof(ApplicationTargetAssembly).Assembly;
        
        // Add endpoints API explorer
        services.AddEndpointsApiExplorer();

        // Add API documentation
        services.AddOpenApi("spec");
        services.AddSwaggerGen();
        
        // Request context for user information and others
        services.AddHttpContextAccessor();

        // Add validators
        services.AddValidatorsFromAssembly(applicationAssembly);
        
        // Add handling buses
        services.AddHandlingBuses(applicationAssembly);
        
        // TODO
        // Add authentication
        // services.AddAuthentication(configuration);
        
        // Add database related services and application context
        services.AddDbContext<ApplicationContext>(
            (serviceProvider, contextOptions) =>
            {
                var cosmosOptions = serviceProvider.GetRequiredService<IOptions<CosmosOptions>>().Value;
                
                contextOptions.UseCosmos(
                    cosmosOptions.ConnectionString,
                    cosmosOptions.DatabaseName,
                    options =>
                    {
                        options.ConnectionMode(ConnectionMode.Direct);
                        options.MaxRequestsPerTcpConnection(16);
                        options.MaxTcpConnectionsPerEndpoint(32);
                    }
                );
            }
        );
        services.AddScoped<IApplicationContext>(provider => provider.GetRequiredService<ApplicationContext>());
        services.AddScoped<ISystemContext>(provider => provider.GetRequiredService<ApplicationContext>());
        services.AddScoped<IUnitOfWorkHandler>(provider => provider.GetRequiredService<ApplicationContext>());
        services.AddScoped<ITransactionHandler>(provider => provider.GetRequiredService<ApplicationContext>());

        // Integration event service
        services.AddScoped<IBusinessEventService, BusinessEventService>();
        
        // Add Health checks
        services.AddApplicationHealthChecks();

        return services;
    }
}