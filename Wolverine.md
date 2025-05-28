# WolverineFx Azure Service Bus Queue Triggers

This document explains how to implement Azure Service Bus queue triggers using WolverineFx 3 in .NET 9.

## 1. Install Required Packages

```xml
<PackageReference Include="WolverineFx.AzureServiceBus" Version="3.0.0" />
<PackageReference Include="Azure.Messaging.ServiceBus" Version="7.17.0" />
```

## 2. Configure Service Bus in Program.cs

```csharp
using Wolverine;
using Wolverine.AzureServiceBus;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWolverine(opts =>
{
    // Configure Azure Service Bus
    opts.UseAzureServiceBus("your-connection-string")
        .AutoProvision()
        .AutoPurgeOnStartup();

    // Configure queue listener
    opts.ListenToAzureServiceBusQueue("your-queue-name")
        .Sequential(); // or .UseDurableInbox() for guaranteed processing
});

var app = builder.Build();

app.Run();
```

## 3. Create Message Handler

```csharp
using Wolverine;

namespace YourApp.Handlers;

public class OrderMessage
{
    public string OrderId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class OrderMessageHandler
{
    public async Task Handle(OrderMessage message, ILogger<OrderMessageHandler> logger)
    {
        logger.LogInformation("Processing order {OrderId} for customer {CustomerName} with amount {Amount}", 
            message.OrderId, message.CustomerName, message.Amount);

        // Your business logic here
        await ProcessOrder(message);
    }

    private async Task ProcessOrder(OrderMessage order)
    {
        // Simulate processing
        await Task.Delay(100);
        // Add your actual processing logic
    }
}
```

## 4. Advanced Configuration with Error Handling

```csharp
using Wolverine;
using Wolverine.AzureServiceBus;
using Wolverine.ErrorHandling;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWolverine(opts =>
{
    opts.UseAzureServiceBus("your-connection-string")
        .AutoProvision();

    opts.ListenToAzureServiceBusQueue("your-queue-name")
        .Sequential()
        .OnException<InvalidOperationException>().RetryTimes(3)
        .OnException<ArgumentException>().MoveToErrorQueue()
        .MaximumParallelization(5);

    // Configure dead letter queue handling
    opts.ListenToAzureServiceBusQueue("your-queue-name/$deadletterqueue")
        .Named("DeadLetterHandler");
});

var app = builder.Build();
app.Run();
```

## 5. Publishing Messages to Queue

```csharp
using Microsoft.AspNetCore.Mvc;
using Wolverine;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IMessageBus _messageBus;

    public OrderController(IMessageBus messageBus)
    {
        _messageBus = messageBus;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] OrderMessage order)
    {
        await _messageBus.PublishAsync(order);
        return Ok($"Order {order.OrderId} queued for processing");
    }
}
```

## Handler Discovery and Configuration

### Automatic Handler Discovery

WolverineFx automatically discovers `OrderMessageHandler` through **convention-based message routing**:

1. **Discovers** all classes with `Handle` methods
2. **Maps** message types to handlers based on the parameter type  
3. **Routes** `OrderMessage` from the queue to `OrderMessageHandler.Handle(OrderMessage message)`

No explicit configuration needed - it's all convention-based!

### Explicit Handler Configuration

If you need more control over handler discovery:

#### 1. Disable Auto-Discovery

```csharp
builder.Host.UseWolverine(opts =>
{
    // Disable automatic handler discovery
    opts.Discovery(x => x.DisableConventionalDiscovery());
    
    opts.UseAzureServiceBus("your-connection-string");
    opts.ListenToAzureServiceBusQueue("your-queue-name");
});
```

#### 2. Register Specific Handler Classes

```csharp
builder.Host.UseWolverine(opts =>
{
    opts.Discovery(x => x.DisableConventionalDiscovery());
    
    // Explicitly register only the handlers you want
    opts.Discovery(x => x.IncludeType<OrderMessageHandler>());
    opts.Discovery(x => x.IncludeType<CustomerMessageHandler>());
    
    opts.UseAzureServiceBus("your-connection-string");
    opts.ListenToAzureServiceBusQueue("your-queue-name");
});
```

#### 3. Register by Assembly

```csharp
builder.Host.UseWolverine(opts =>
{
    opts.Discovery(x => x.DisableConventionalDiscovery());
    
    // Include only specific assemblies
    opts.Discovery(x => x.IncludeAssembly(typeof(OrderMessageHandler).Assembly));
    
    opts.UseAzureServiceBus("your-connection-string");
    opts.ListenToAzureServiceBusQueue("your-queue-name");
});
```

#### 4. Register by Namespace

```csharp
builder.Host.UseWolverine(opts =>
{
    opts.Discovery(x => x.DisableConventionalDiscovery());
    
    // Include only handlers from specific namespace
    opts.Discovery(x => x.IncludeTypesNamed(name => name.Contains("Handlers")));
    
    opts.UseAzureServiceBus("your-connection-string");
    opts.ListenToAzureServiceBusQueue("your-queue-name");
});
```

#### 5. Custom Discovery Rules

```csharp
builder.Host.UseWolverine(opts =>
{
    opts.Discovery(x => 
    {
        x.DisableConventionalDiscovery();
        
        // Custom rule: only classes ending with "Handler"
        x.IncludeTypes(type => 
            type.Name.EndsWith("Handler") && 
            type.GetMethods().Any(m => m.Name == "Handle"));
    });
    
    opts.UseAzureServiceBus("your-connection-string");
    opts.ListenToAzureServiceBusQueue("your-queue-name");
});
```

#### 6. Manual Handler Registration

```csharp
builder.Host.UseWolverine(opts =>
{
    opts.Discovery(x => x.DisableConventionalDiscovery());
    
    // Manually configure message routing
    opts.Policies.ForMessagesOfType<OrderMessage>()
        .HandledBy<OrderMessageHandler>();
    
    opts.UseAzureServiceBus("your-connection-string");
    opts.ListenToAzureServiceBusQueue("your-queue-name");
});
```

### Alternative Explicit Configurations

#### Explicit Message Type Routing

```csharp
builder.Host.UseWolverine(opts =>
{
    opts.UseAzureServiceBus("your-connection-string");
    
    // Explicitly route OrderMessage from specific queue to handler
    opts.PublishMessage<OrderMessage>()
        .ToAzureServiceBusQueue("your-queue-name");
        
    opts.ListenToAzureServiceBusQueue("your-queue-name")
        .HandlesMessage<OrderMessage>();
});
```

#### Named Handler Configuration

```csharp
builder.Host.UseWolverine(opts =>
{
    opts.UseAzureServiceBus("your-connection-string");
    
    opts.ListenToAzureServiceBusQueue("your-queue-name")
        .Named("OrderProcessor")
        .HandlesMessage<OrderMessage>();
});
```

#### Multiple Message Types on Same Queue

```csharp
public class MultiMessageHandler
{
    // Both methods will listen to the same queue
    public async Task Handle(OrderMessage message, ILogger logger)
    {
        // Handle orders
    }
    
    public async Task Handle(CustomerMessage message, ILogger logger)
    {
        // Handle customers
    }
}
```

## Best Practice Recommendation

For **performance** and **explicit control**, consider:

```csharp
builder.Host.UseWolverine(opts =>
{
    // Only scan specific assemblies instead of all assemblies
    opts.Discovery(x => x.IncludeAssembly(typeof(Program).Assembly));
    
    opts.UseAzureServiceBus("your-connection-string");
    opts.ListenToAzureServiceBusQueue("your-queue-name");
});
```

This gives you control while still using conventions within your specific assemblies.

## Key Features

- **AutoProvision()**: Automatically creates queues if they don't exist
- **Sequential()**: Processes messages one at a time
- **Error Handling**: Built-in retry policies and dead letter queue support
- **Message Publishing**: Use `IMessageBus` to send messages to queues
- **Convention-based**: Handlers are automatically discovered and mapped by message type
- **Flexible Configuration**: From full auto-discovery to explicit manual registration