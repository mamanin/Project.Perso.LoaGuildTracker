# Wolverine Migration Guide

## Overview
This guide covers migrating from MediatR to Wolverine in the WildGrowth project. Wolverine provides better performance through source generation and offers more flexible pipeline handling.

## Key Differences: MediatR vs Wolverine

| Feature | MediatR | Wolverine |
|---------|---------|-----------|
| Handler Interfaces | Required (`IRequestHandler<T,R>`) | Optional (convention-based) |
| Performance | Reflection-based | Source generation + compiled expressions |
| Pipeline Behavior | `IPipelineBehavior<T,R>` | Middleware + Policies |
| Event Publishing | `IPublisher.Publish()` | `IMessageBus.PublishAsync()` |
| Discovery | Manual registration | Auto-discovery by convention |
| Method Injection | Constructor only | Constructor + Method injection |

## Pipeline Behavior Migration

### MediatR IPipelineBehavior
```csharp
// Old MediatR approach
public class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Before logic
        var response = await next();
        // After logic
        return response;
    }
}
```

### Wolverine Conventional Middleware
```csharp
// New Wolverine approach using conventions
public class UnitOfWorkMiddleware
{
    private readonly IUnitOfWork _unitOfWork;

    public UnitOfWorkMiddleware(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Called before the handler
    public async Task BeforeAsync()
    {
        // Setup logic before handler execution
        await _unitOfWork.BeginAsync();
    }

    // Called after successful handler execution
    public async Task AfterAsync()
    {
        // Success logic
        await _unitOfWork.CommitAsync();
    }

    // Called in finally block (always executed)
    public async Task FinallyAsync()
    {
        // Cleanup logic
        _unitOfWork.Dispose();
    }
}

// Or using static methods for better performance
public static class UnitOfWorkMiddleware
{
    // Before the handler
    public static async Task BeforeAsync(IUnitOfWork unitOfWork)
    {
        await unitOfWork.BeginAsync();
    }

    // After successful execution
    public static async Task AfterAsync(IUnitOfWork unitOfWork)
    {
        await unitOfWork.CommitAsync();
    }

    // In finally block
    public static async Task FinallyAsync(IUnitOfWork unitOfWork, ILogger logger)
    {
        try
        {
            unitOfWork.Dispose();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error disposing unit of work");
        }
    }
}
```

### Wolverine Middleware Conventions

Wolverine uses **method name conventions** for middleware:

| Timing | Method Names |
|--------|-------------|
| Before Handler | `Before`, `BeforeAsync`, `Load`, `LoadAsync`, `Validate`, `ValidateAsync` |
| After Handler | `After`, `AfterAsync`, `PostProcess`, `PostProcessAsync` |
| Finally Block | `Finally`, `FinallyAsync` |

### Generated Code Structure
```csharp
// Wolverine generates code like this:
middleware.Before();
try
{
    // call the actual handler methods
    middleware.After();
}
finally
{
    middleware.Finally();
}
```

### Registering Middleware
```csharp
services.AddWolverine(opts =>
{
    // Apply to all handlers
    opts.Policies.Add<UnitOfWorkMiddleware>();
    
    // Apply only to specific message types
    opts.Policies.ForMessagesOfType<ICommand>()
        .AddMiddleware<UnitOfWorkMiddleware>();
    
    // Apply with filtering
    opts.Policies.AddMiddleware<UnitOfWorkMiddleware>(chain =>
        chain.MessageType.IsInNamespace("MyApp.Commands"));
});
```

### Middleware with Attributes
```csharp
// Apply to specific handlers
public class CreateUserHandler
{
    [Middleware(typeof(UnitOfWorkMiddleware))]
    public async Task<UserCreatedEvent> Handle(CreateUserCommand command)
    {
        // Handler implementation
    }
}

// Or apply to entire class
[Middleware(typeof(UnitOfWorkMiddleware))]
public class UserHandlers
{
    // All handlers in this class get the middleware
    public async Task Handle(CreateUserCommand command) { }
    public async Task Handle(UpdateUserCommand command) { }
}
```

## Notifications/Events Migration

### MediatR Notifications
```csharp
// Old MediatR approach
public class UserCreatedHandler : INotificationHandler<UserCreated>
{
    public async Task Handle(UserCreated notification, CancellationToken cancellationToken)
    {
        // Handle event
    }
}

// Publishing
await _publisher.Publish(new UserCreated(userId));
```

### Wolverine Events
```csharp
// New Wolverine approach
public class UserCreatedHandler
{
    public async Task Handle(UserCreated @event)
    {
        // Handle event
    }
}

// Publishing
await _messageBus.PublishAsync(new UserCreated(userId));
```

## Handler Interfaces (Optional but Recommended)

To maintain explicit contracts and enforce method signatures:

```csharp
// Define generic interfaces
public interface ICommandHandler<in TCommand>
{
    Task Handle(TCommand command);
}

public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> Handle(TQuery query);
}

public interface IEventHandler<in TEvent>
{
    Task Handle(TEvent @event);
}

// Implement interfaces
public class CreateUserHandler : ICommandHandler<CreateUserCommand>
{
    public async Task Handle(CreateUserCommand command)
    {
        // Implementation
    }
}
```

## Dependency Injection

### Constructor Injection (Standard)
```csharp
public class CreateUserHandler : ICommandHandler<CreateUserCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;

    public CreateUserHandler(IUserRepository userRepository, IEmailService emailService)
    {
        _userRepository = userRepository;
        _emailService = emailService;
    }

    public async Task Handle(CreateUserCommand command)
    {
        // Use injected dependencies
    }
}
```

### Method Injection (Wolverine Special Feature)
```csharp
public class CreateUserHandler : ICommandHandler<CreateUserCommand>
{
    // No constructor needed!
    public async Task Handle(
        CreateUserCommand command,
        IUserRepository userRepository,
        IEmailService emailService,
        ILogger<CreateUserHandler> logger)
    {
        // Dependencies automatically injected into method
    }
}
```

### Constructor Patterns in Wolverine

**✅ Constructors are fully supported!** Wolverine works with standard .NET dependency injection patterns:

```csharp
// Standard constructor injection works perfectly
public class OrderHandler : ICommandHandler<CreateOrderCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentService _paymentService;
    private readonly ILogger<OrderHandler> _logger;

    public OrderHandler(
        IOrderRepository orderRepository,
        IPaymentService paymentService,
        ILogger<OrderHandler> logger)
    {
        _orderRepository = orderRepository;
        _paymentService = paymentService;
        _logger = logger;
    }

    public async Task<OrderCreatedEvent> Handle(CreateOrderCommand command)
    {
        // Use constructor-injected dependencies
        _logger.LogInformation("Processing order for {CustomerId}", command.CustomerId);
        
        var order = await _orderRepository.CreateAsync(command);
        await _paymentService.ProcessPaymentAsync(order.Id, command.PaymentInfo);
        
        return new OrderCreatedEvent(order.Id, order.CustomerId);
    }
}
```

**When to use Constructor vs Method Injection:**

- **Constructor Injection**: Core dependencies, services used in multiple methods, better for testing
- **Method Injection**: Optional dependencies, rarely used services, cleaner for simple handlers
- **Mixed Approach**: Combine both as needed

## Complete Implementation Example

### 1. Messages Definition
```csharp
// Commands
public record CreateUserCommand(string Email, string Name);
public record UpdateUserCommand(int UserId, string Email, string Name);

// Queries  
public record GetUserQuery(int UserId);
public record GetUsersQuery(int Page, int PageSize);

// Events
public record UserCreatedEvent(int UserId, string Email, string Name);
public record UserUpdatedEvent(int UserId, string Email);

// DTOs
public record UserDto(int Id, string Email, string Name);
public record UsersPageDto(List<UserDto> Users, int TotalCount);
```

### 2. Handlers Implementation

#### Constructor Injection (Standard DI Pattern)
```csharp
// Command Handler with Constructor Injection
public class CreateUserHandler : ICommandHandler<CreateUserCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<CreateUserHandler> _logger;

    public CreateUserHandler(IUserRepository userRepository, ILogger<CreateUserHandler> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<UserCreatedEvent> Handle(CreateUserCommand command)
    {
        _logger.LogInformation("Creating user with email {Email}", command.Email);
        
        var user = new User { Email = command.Email, Name = command.Name };
        await _userRepository.CreateAsync(user);
        
        // Return event to be published automatically
        return new UserCreatedEvent(user.Id, user.Email, user.Name);
    }
}

// Query Handler with Constructor Injection
public class GetUserHandler : IQueryHandler<GetUserQuery, UserDto>
{
    private readonly IUserRepository _userRepository;

    public GetUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> Handle(GetUserQuery query)
    {
        var user = await _userRepository.GetByIdAsync(query.UserId);
        return new UserDto(user.Id, user.Email, user.Name);
    }
}

// Event Handler with Constructor Injection
public class UserCreatedHandler : IEventHandler<UserCreatedEvent>
{
    private readonly IEmailService _emailService;
    private readonly ILogger<UserCreatedHandler> _logger;

    public UserCreatedHandler(IEmailService emailService, ILogger<UserCreatedHandler> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Handle(UserCreatedEvent @event)
    {
        _logger.LogInformation("User created: {UserId}", @event.UserId);
        await _emailService.SendWelcomeEmailAsync(@event.Email);
    }
}

public class UserCreatedAuditHandler : IEventHandler<UserCreatedEvent>
{
    private readonly IAuditService _auditService;

    public UserCreatedAuditHandler(IAuditService auditService)
    {
        _auditService = auditService;
    }

    public async Task Handle(UserCreatedEvent @event)
    {
        await _auditService.LogAsync($"User {@event.UserId} was created");
    }
}
```

#### Method Injection (Wolverine Special Feature)
```csharp
// Alternative: Method Injection (no constructors needed)
public class CreateUserHandlerMethodInjection : ICommandHandler<CreateUserCommand>
{
    public async Task<UserCreatedEvent> Handle(
        CreateUserCommand command,
        IUserRepository userRepository,
        ILogger<CreateUserHandlerMethodInjection> logger)
    {
        logger.LogInformation("Creating user with email {Email}", command.Email);
        
        var user = new User { Email = command.Email, Name = command.Name };
        await userRepository.CreateAsync(user);
        
        return new UserCreatedEvent(user.Id, user.Email, user.Name);
    }
}

// Query Handler with Method Injection
public class GetUserHandlerMethodInjection : IQueryHandler<GetUserQuery, UserDto>
{
    public async Task<UserDto> Handle(
        GetUserQuery query,
        IUserRepository userRepository)
    {
        var user = await userRepository.GetByIdAsync(query.UserId);
        return new UserDto(user.Id, user.Email, user.Name);
    }
}
```

#### Mixed Approach (Constructor + Method Injection)
```csharp
// Some dependencies via constructor, others via method
public class UpdateUserHandler : ICommandHandler<UpdateUserCommand>
{
    private readonly ILogger<UpdateUserHandler> _logger;

    // Core dependencies via constructor
    public UpdateUserHandler(ILogger<UpdateUserHandler> logger)
    {
        _logger = logger;
    }

    // Other dependencies via method injection
    public async Task<UserUpdatedEvent> Handle(
        UpdateUserCommand command,
        IUserRepository userRepository,
        IEmailService emailService)
    {
        _logger.LogInformation("Updating user {UserId}", command.UserId);
        
        var user = await userRepository.GetByIdAsync(command.UserId);
        user.Email = command.Email;
        user.Name = command.Name;
        
        await userRepository.UpdateAsync(user);
        await emailService.SendUpdateNotificationAsync(user.Email);
        
        return new UserUpdatedEvent(user.Id, user.Email);
    }
}
```

### 3. Service Registration
```csharp
// Updated ServiceCollectionExtensions.cs
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace WildGrowth.Configuration;

public static class ServiceCollectionExtensions
{
    public static void AddHandlingBuses(this IServiceCollection services)
    {
        // Just add Wolverine - no manual registration needed!
        services.AddWolverine();
    }

    public static void AddHandlingBusesFromAssembly(this IServiceCollection services, Assembly targetAssembly)
    {
        services.AddWolverine(opts =>
        {
            // Wolverine will auto-discover all handlers
            opts.Discovery.IncludeAssembly(targetAssembly);
        });
    }

    public static void AddHandlingBusesFromAssemblies(this IServiceCollection services, params Assembly[] targetAssemblies)
    {
        // ⚠️ IMPORTANT: Only call AddWolverine() ONCE!
        services.AddWolverine(opts =>
        {
            opts.Discovery.IncludeAssemblies(targetAssemblies);
            
            // Add middleware/policies here if needed
            // opts.Policies.Add<UnitOfWorkPolicy>();
        });
    }
}
```

### 4. Application Startup
```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// Register your business services (still required!)
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IAuditService, AuditService>();

// Add Wolverine with auto-discovery from multiple assemblies
builder.Services.AddHandlingBusesFromAssemblies(
    typeof(CreateUserHandler).Assembly,  // Application layer
    typeof(InfrastructureService).Assembly, // Infrastructure layer
    Assembly.GetExecutingAssembly()     // Current assembly
);

var app = builder.Build();
```

### 5. Usage in Controllers
```csharp
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IMessageBus _messageBus;

    public UsersController(IMessageBus messageBus)
    {
        _messageBus = messageBus;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserCommand command)
    {
        // Wolverine automatically calls handler and publishes returned event
        var @event = await _messageBus.InvokeAsync<UserCreatedEvent>(command);
        return Ok(new { UserId = @event.UserId });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var query = new GetUserQuery(id);
        var user = await _messageBus.InvokeAsync<UserDto>(query);
        return Ok(user);
    }
}
```

## Important Notes

### What Gets Auto-Registered vs Manual Registration

✅ **Auto-registered by .NET/Wolverine:**
- `ILogger<T>`
- `IConfiguration`
- `IServiceProvider`
- `IMessageBus` (by Wolverine)
- **Handlers** (by Wolverine auto-discovery)

❌ **Must be manually registered:**
- Your business services (`IUserRepository`, `IEmailService`, etc.)
- Third-party services
- Custom application services

### Key Rules

1. **Only call `AddWolverine()` once** - include multiple assemblies in the same call
2. **Use `IMessageBus` only** - no need for direct handler injection unless specifically needed
3. **Handlers are auto-discovered** - no manual registration required
4. **Business services still need DI registration** - Wolverine doesn't register your custom services
5. **Events returned from handlers are auto-published** - great for domain events

## Migration Checklist

- [ ] Replace `IRequestHandler<T,R>` with convention-based handlers
- [ ] Replace `INotificationHandler<T>` with event handlers
- [ ] Replace `IPipelineBehavior<T,R>` with Wolverine middleware
- [ ] Update service registration to use `AddWolverine()`
- [ ] Replace `IMediator`/`IPublisher` with `IMessageBus`
- [ ] Remove manual handler registrations
- [ ] Keep business service registrations
- [ ] Test auto-discovery is working correctly

## Benefits of Migration

- **Better Performance**: Source generation vs reflection
- **Cleaner Code**: Less boilerplate, convention-based
- **Flexible DI**: Method injection in addition to constructor injection
- **Auto-Discovery**: No manual handler registration needed
- **Better Event Handling**: Multiple handlers per event, automatic publishing