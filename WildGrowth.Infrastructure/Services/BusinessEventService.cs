using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WildGrowth.Application.Services;
using WildGrowth.BusinessEvents.BusinessEvents;
using WildGrowth.Infrastructure.Application;
using WildGrowth.Infrastructure.Extensions;
using WildGrowth.Infrastructure.Infrastructure;
using WildGrowth.Infrastructure.Persistence.Internal;

namespace WildGrowth.Infrastructure.Services;

public class BusinessEventService : IBusinessEventService
{
    private readonly ILogger<BusinessEventService> _logger;
    private readonly JsonSerializerOptions _serializerOptions;
    private readonly ISystemContext _systemContext;
    private readonly ITransactionHandler _transactionHandler;

    public BusinessEventService(
        ISystemContext systemContext,
        ILogger<BusinessEventService> logger,
        ITransactionHandler transactionHandler
    )
    {
        _systemContext = systemContext;
        _logger = logger;
        _transactionHandler = transactionHandler;
        _serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true, PropertyNameCaseInsensitive = true
        };
    }

    public async Task EnqueueAsync<TBusinessEvent>(
        TBusinessEvent integrationEvent,
        CancellationToken cancellationToken
    ) where TBusinessEvent : BusinessEvent
    {
        var integrationEventType = typeof(TBusinessEvent);
        
        _logger.DebugEnqueuingBusinessEvent(
            integrationEventType.Name,
            integrationEvent.Id
        );
        
        var transactionIdentifier = _transactionHandler.GetTransactionIdentifier();
        
        var eventBody = JsonSerializer.Serialize(
            integrationEvent,
            integrationEventType,
            _serializerOptions
        );

        var eventLogEntry = new BusinessEventLog(
            integrationEvent.Id,
            integrationEvent.CreationDate,
            integrationEvent.GetType().Name,
            eventBody,
            transactionIdentifier
        );
        
        await _systemContext.IntegrationEventLogs.AddAsync(
            eventLogEntry,
            cancellationToken
        );
    }

    public async Task PublishAsync(Guid transactionId, CancellationToken cancellationToken)
    {
        var pendingEvents = await _systemContext
            .IntegrationEventLogs
            .Where(e => e.TransactionId == transactionId)
            .ToListAsync(cancellationToken);
        
        foreach (var integrationEvent in pendingEvents)
        {
            _logger.DebugPublishingBusinessEvent(integrationEvent.EventName, integrationEvent.EventId);

            try
            {
                integrationEvent.MarkEventAsInProgress();
                await _systemContext.SaveChangesDirectAsync(cancellationToken);
                integrationEvent.MarkEventAsPublished();
                await _systemContext.SaveChangesDirectAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.ErrorPublishingIntegrationEvent(integrationEvent.EventName, integrationEvent.EventId, ex);

                integrationEvent.MarkEventAsFailed();
                await _systemContext.SaveChangesDirectAsync(cancellationToken);
            }
        }
    }
}