using Azure.Core;
using FluentValidation;
using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;
using WildGrowth.Application;
using WildGrowth.Application.Contexts;
using WildGrowth.Application.Repositories.AppData;
using WildGrowth.Application.Repositories.Configurations;
using WildGrowth.Application.Repositories.Tables;
using WildGrowth.Application.Services;
using WildGrowth.Infrastructure;
using WildGrowth.Infrastructure.Application;
using WildGrowth.Infrastructure.Configuration;
using WildGrowth.Infrastructure.Extensions;
using WildGrowth.Infrastructure.Infrastructure;
using WildGrowth.Infrastructure.Options;
using WildGrowth.Infrastructure.Persistence;
using WildGrowth.Infrastructure.Repositories.AppData;
using WildGrowth.Infrastructure.Repositories.Configurations.Proxies;
using WildGrowth.Infrastructure.Repositories.Tables;
using WildGrowth.Infrastructure.Services;

namespace WildGrowth.Api.Configuration;

/// <summary>
///     Service collection extensions for application purpose.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Set up the services to let the application running as intended.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <param name="credentials"></param>
    /// <returns></returns>
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration,
        TokenCredential credentials)
    {
        var applicationAssembly = typeof(ApplicationTargetAssembly).Assembly;
        var infrastructureAssembly = typeof(InfrastructureTargetAssembly).Assembly;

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

        // Add authentication
        services.AddAuthentication(configuration);

        // Add caching
        // TODO: update nugget package when released
#pragma warning disable EXTEXP0018
        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromDays(1)
            };
        });
#pragma warning restore EXTEXP0018
        
        // Add CORS
        services.AddCors(options =>
        {
            options.AddPolicy(ApplicationOptions.AllowCorsClientApp,
                policy => policy
                    .WithOrigins(
                        configuration
                            .GetSection(ApplicationOptions.OptionsKey)
                            .Get<ApplicationOptions>()!
                            .ClientAppUrl)
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });

        // Add Azure services
        services.AddAzureClients(builder =>
        {
            // Define Azure identity credential for all clients
            builder
                .UseCredential(credentials);

            // Add table service client
            builder
                .AddNotifyingTableServiceClient(
                    configuration
                        .GetSection(TableStorageOptions.OptionsKey)
                        .Get<TableStorageOptions>()!
                        .ConnectionString);

            builder
                .AddWebPubSubServiceClient(
                    configuration
                        .GetSection(WebPubSubOptions.OptionsKey));
        });

        // Add table related services and table context
        services.AddScoped<TableContext>();
        services.AddScoped<ITableContext>(provider => provider.GetRequiredService<TableContext>());
        services.AddScoped<IUnitOfWorkTableBehavior>(provider => provider.GetRequiredService<TableContext>());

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
        services.AddScoped<IUnitOfWorkApplicationBehavior>(provider => provider.GetRequiredService<ApplicationContext>());

        // Add repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICharacterRepository, CharacterRepository>();
        services.AddScoped<IGuildRepository, GuildRepository>();
        services.AddScoped<IRaidRepository, RaidRepositoryProxy>();
        services.AddScoped<IClassRepository, ClassRepositoryProxy>();
        services.AddScoped<IUserCharacterRelationRepository, UserCharacterRelationRepository>();
        services.AddScoped<IUserGuildRelationRepository, UserGuildRelationRepository>();
        services.AddScoped<IGuildCharacterRelationRepository, GuildCharacterRelationRepository>();
        services.AddScoped<IGuildSharedCodeRepository, GuildSharedCodeRepository>();
        
        // Add services
        services.AddScoped<IBusinessEventService, WebPubSubService>();

        // Add Health checks
        services.AddApplicationHealthChecks();

        return services;
    }
}
