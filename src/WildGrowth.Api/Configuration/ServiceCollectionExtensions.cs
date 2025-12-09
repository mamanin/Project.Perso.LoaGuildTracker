using Azure.Core;
using FluentValidation;
using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Quartz;
using WildGrowth.AccessManagement.Factory;
using WildGrowth.AccessManagement.Services;
using WildGrowth.Application.Behaviors;
using WildGrowth.Configuration.Extensions;
using WildGrowth.Configuration.Transformers;
using WildGrowth.Constants;
using WildGrowth.Core.Mapper.Extensions;
using WildGrowth.Core.Mediator.Extensions;
using WildGrowth.Core.TableSet.Extensions;
using WildGrowth.Infrastructure;
using WildGrowth.Jobs;
using WildGrowth.Options;
using WildGrowth.Persistence;
using WildGrowth.QueueTriggers;
using WildGrowth.Repositories.AppData;
using WildGrowth.Repositories.Configurations;
using WildGrowth.Repositories.Configurations.Proxies;
using WildGrowth.Repositories.Tables;
using WildGrowth.Services;
using WildGrowth.Services.Abstractions;

namespace WildGrowth.Configuration;

/// <summary>
///     Service collection extensions for application purpose.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Configure the services to let the application running as intended.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="environment"></param>
    /// <param name="configuration"></param>
    /// <param name="credentials"></param>
    public static void AddApplicationServices(
        this IServiceCollection services,
        IWebHostEnvironment environment,
        IConfiguration configuration,
        TokenCredential credentials)
    {
        var applicationAssembly = typeof(IApplicationTargetAssembly).Assembly;
        var accessManagementAssembly = typeof(IAccessManagementTargetAssembly).Assembly;

        // Add endpoints API explorer
        services.AddEndpointsApiExplorer();

        // Add API documentation
        services.AddOpenApi(options =>
        {
            options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        });

        // Request context for user information and others
        services.AddHttpContextAccessor();

        // Add validators
        services.AddValidatorsFromAssembly(applicationAssembly);

        // Add authentication
        services.AddAuthentication(configuration);

        // Add caching
        services.AddHybridCache(options =>
        {
            options.DefaultEntryOptions = new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromDays(1)
            };
        });

        // Add CORS
        services.AddCors(options =>
        {
            var applicationOptions = configuration
                .GetRequiredSection<ClientApplicationOptions>();

            options.AddPolicy(
                ClientApplicationOptions.AllowCorsClientApp,
                policy => policy
                    .WithOrigins(environment.IsLocal() ? ["*"] : applicationOptions.Endpoint)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
            );
        });

        // Add Azure services
        services.AddAzureClients(builder =>
        {
            // Define Azure identity credential for all clients
            builder
                .UseCredential(credentials);

            // Add table service client
            var storageOptions = configuration
                .GetRequiredSection<TableStorageOptions>();

            builder.AddTableServiceClient(
                storageOptions.Endpoint.GetRequiredUri()
            );

            builder.AddTableSetServiceClient(
                storageOptions.Endpoint.GetRequiredUri(),
                credentials
            );

            // Add Web Pub Sub service client
            var webPubSubOptions = configuration
                .GetRequiredSection<WebPubSubOptions>();

            builder.AddWebPubSubServiceClient(
                webPubSubOptions.Endpoint.GetRequiredUri(),
                webPubSubOptions.Hub,
                credentials
            );

            // Add Service Bus service client
            var serviceBusOptions = configuration
                .GetRequiredSection<ServiceBusOptions>();

            builder.ApplyConditionalAzureRegistrations(
                environment.IsAspire(),
                b => b.AddLocalServiceBusClient(configuration),
                b => b.AddServiceBusClientWithNamespace(serviceBusOptions.Endpoint)
            );
        });

        // Add table related services and table context
        services.AddScoped<TableContext>();
        services.AddScoped<ITableContext>(provider => provider.GetRequiredService<TableContext>());
        services.AddScoped<ITransactionalOutboxHandler>(provider => provider.GetRequiredService<TableContext>());

        // Add database related services and application context
        services.AddDbContext<ApplicationContext>((serviceProvider, contextOptions) =>
        {
            var cosmosOptions = serviceProvider.GetRequiredService<IOptions<CosmosOptions>>().Value;

            contextOptions.UseCosmos(
                cosmosOptions.Endpoint,
                credentials,
                cosmosOptions.DatabaseName,
                options =>
                {
                    options.ConnectionMode(ConnectionMode.Direct);
                    options.MaxRequestsPerTcpConnection(16);
                    options.MaxTcpConnectionsPerEndpoint(32);
                }
            );
        });
        services.AddScoped<IApplicationContext>(provider => provider.GetRequiredService<ApplicationContext>());
        services.AddScoped<ITransactionalOutboxHandler>(provider => provider.GetRequiredService<ApplicationContext>());

        // Add mappers
        services.AddMappers(config =>
        {
            config
                .Discovery
                .RegisterAssembly(applicationAssembly);
        });

        // Add handlers
        services.AddMediator(config =>
        {
            config
                .Discovery
                .RegisterAssembly(applicationAssembly)
                .RegisterAssembly(accessManagementAssembly);

            config
                .Behavior
                .RegisterBehavior(typeof(DiscordEnvelopeBehavior<,>))
                .RegisterBehavior(typeof(TransactionalOutboxBehavior<,>))
                .RegisterBehavior(typeof(DiscordEntityRelationsBehavior<,>))
                .RegisterBehavior(typeof(DiscordAccessManagementBehavior<,>))
                .RegisterBehavior(typeof(QueueMessageBehavior<,>))
                .RegisterBehavior(typeof(EntityAuditTrailBehavior<,>));

            config
                .Policies
                .EnableLogging()
                .ConfigureErrorLog(LogLevel.Error);
        });

        // Add quartz
        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
            options.AwaitApplicationStarted = true;
        });

        services.AddQuartz(config =>
        {
            var weeklyTrackersResetJobKey = new JobKey(nameof(WeeklyTrackersResetJob));

            config.AddJob<WeeklyTrackersResetJob>(opts => opts
                .WithIdentity(weeklyTrackersResetJobKey)
            );

            config.AddTrigger(opts => opts
                    .ForJob(weeklyTrackersResetJobKey)
                    .WithIdentity($"{weeklyTrackersResetJobKey.Name}Trigger")
                    .WithCronSchedule(WeeklyTrackersResetJob.CronSchedule)
                // .WithCronSchedule("0 */5 * * * ?") // For testing purposes, runs every 5 minutes
            );
        });

        // Add background services
        services.AddHostedService<EventCommandQueueTrigger>();
        services.AddHostedService<ResetCharacterTrackerQueueTrigger>();

        // Add repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICharacterRepository, CharacterRepository>();
        services.AddScoped<IGuildRepository, GuildRepository>();

        services.AddScoped<IRaidRepository, RaidRepositoryProxy>();
        services.AddScoped<IClassRepository, ClassRepositoryProxy>();

        services.AddScoped<IUserAccessRoleRepository, UserAccessRoleRepository>();
        services.AddScoped<IUserCharacterRelationRepository, UserCharacterRelationRepository>();
        services.AddScoped<IUserGuildRelationRepository, UserGuildRelationRepository>();
        services.AddScoped<IGuildCharacterRelationRepository, GuildCharacterRelationRepository>();
        services.AddScoped<IGuildSharedCodeRepository, GuildSharedCodeRepository>();
        services.AddScoped<IEntityDiscordRelationRepository, EntityDiscordRelationRepository>();
        services.AddScoped<IEntityAuditTrailRepository, EntityAuditTrailRepository>();
        services.AddScoped<IJobExecutionLockRepository, JobExecutionLockRepository>();

        // Add services
        services.AddScoped<IWebPubSubService, WebPubSubService>();
        services.AddScoped<IEventNotificationSenderService, EventNotificationSenderService>();
        services.AddScoped<IResetCharacterTrackerSenderService, ResetCharacterTrackerSenderService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddKeyedSingleton<IQueueListenerService, EventCommandListenerService>(QueueListenerKeys.EventCommandQueueListener);
        services.AddKeyedSingleton<IQueueListenerService, ResetCharacterTrackerQueueListenerService>(QueueListenerKeys.ResetCharacterTrackerQueueListener);

        // Add factories
        services.AddScoped<IUserAccessRoleFactory, UserAccessRoleFactory>();

        // Add Health checks
        services.AddApplicationHealthChecks();
    }
}
