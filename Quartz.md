# Quartz 3 Implementation in .NET 9

This guide shows how to implement a cron job using Quartz 3 in .NET 9 that runs every minute.

## Installation

First, install the required NuGet packages:

```bash
dotnet add package Quartz
dotnet add package Quartz.Extensions.Hosting
```

## Basic Implementation

### 1. Create a Job Class

```csharp
using Quartz;

namespace LostArkGuild.Jobs;

public class MinutelyJob : IJob
{
    private readonly ILogger<MinutelyJob> _logger;

    public MinutelyJob(ILogger<MinutelyJob> logger)
    {
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("MinutelyJob executed at: {time}", DateTimeOffset.Now);
        
        // Your job logic here
        await DoWork();
    }

    private async Task DoWork()
    {
        // Simulate some work
        await Task.Delay(1000);
        Console.WriteLine($"Job completed at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    }
}
```

### 2. Configure Quartz in Program.cs

```csharp
using Quartz;
using LostArkGuild.Jobs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure Quartz
builder.Services.AddQuartz(q =>
{
    // Use a scoped container for jobs
    q.UseMicrosoftDependencyInjection();

    // Create a "key" for the job
    var jobKey = new JobKey("MinutelyJob");

    // Register the job with the container
    q.AddJob<MinutelyJob>(opts => opts.WithIdentity(jobKey));

    // Create a trigger for the job - runs every minute
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("MinutelyJob-trigger")
        .WithCronSchedule("0 * * * * ?") // Every minute at second 0
    );
});

// Add the Quartz hosted service
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.MapControllers();

app.Run();
```

## Cron Expression Explanation

The cron expression `"0 * * * * ?"` means:
- `0` - At second 0
- `*` - Every minute
- `*` - Every hour
- `*` - Every day
- `*` - Every month
- `?` - Any day of week

## Alternative: Using SimpleSchedule

If you prefer a simpler approach without cron expressions:

```csharp
// In Program.cs, replace the cron trigger with:
q.AddTrigger(opts => opts
    .ForJob(jobKey)
    .WithIdentity("MinutelyJob-trigger")
    .WithSimpleSchedule(x => x
        .WithIntervalInMinutes(1)
        .RepeatForever())
    .StartNow()
);
```

## Frequently Asked Questions

### Why DoWork()?

The `DoWork()` method separates your actual business logic from the Quartz job infrastructure. You don't need it - you can put your logic directly in `Execute()`:

```csharp
public async Task Execute(IJobExecutionContext context)
{
    _logger.LogInformation("Job executed at: {time}", DateTimeOffset.Now);
    
    // Put your actual logic directly here
    // For example: send emails, process data, cleanup files, etc.
    await Task.Delay(1000);
    Console.WriteLine($"Job completed at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
}
```

### What is UseMicrosoftDependencyInjection() for?

This tells Quartz to use .NET's built-in dependency injection container to create job instances:

- **Without it**: Quartz creates jobs using `new MyJob()` (no DI)
- **With it**: Jobs are created through DI container, constructor injection works, scoped services are properly handled

### What does AddQuartzHostedService() do?

This registers Quartz as a **hosted service** in .NET:
- Starts the Quartz scheduler when your app starts
- Stops it gracefully when your app shuts down
- Integrates with .NET's application lifetime management
- Without this, Quartz wouldn't automatically start

### What does WaitForJobsToComplete mean?

This controls what happens during application shutdown:

- **`true`** (recommended): App waits for running jobs to finish before shutting down
- **`false`**: App shuts down immediately, potentially interrupting running jobs

Example scenario:
```
App shutdown initiated → Job is running for 30 seconds
- With true: Wait 30 seconds, let job finish, then shutdown
- With false: Kill job immediately, shutdown now
```

## Best Practices

### Is DoWork() a Good Practice?

**Yes, it's generally a good practice** to separate your business logic from the Quartz job implementation.

#### Benefits:

1. **Separation of Concerns**
```csharp
public class MinutelyJob : IJob
{
    private readonly IEmailService _emailService;
    private readonly ILogger<MinutelyJob> _logger;

    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            _logger.LogInformation("Starting email job");
            await DoWork();
            _logger.LogInformation("Email job completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email job failed");
            throw; // Re-throw for Quartz retry mechanisms
        }
    }

    private async Task DoWork()
    {
        // Pure business logic - no Quartz concerns
        var pendingEmails = await _emailService.GetPendingEmailsAsync();
        await _emailService.SendBulkEmailsAsync(pendingEmails);
    }
}
```

2. **Easier Unit Testing**
```csharp
// You can test business logic without mocking IJobExecutionContext
[Test]
public async Task DoWork_Should_Process_Emails()
{
    // Arrange
    var emailService = new Mock<IEmailService>();
    var job = new MinutelyJob(emailService.Object, logger);
    
    // Act - can test DoWork directly if made internal/public
    await job.DoWork();
    
    // Assert
    emailService.Verify(x => x.SendBulkEmailsAsync(It.IsAny<List<Email>>()), Times.Once);
}
```

3. **Reusability**
```csharp
public class EmailProcessingService
{
    public async Task ProcessPendingEmails()
    {
        // Business logic here
    }
}

// Job just orchestrates
public class MinutelyJob : IJob
{
    private readonly EmailProcessingService _service;

    public async Task Execute(IJobExecutionContext context)
    {
        await _service.ProcessPendingEmails(); // Reusable elsewhere
    }
}
```

### Recommended Pattern: Extract to Service

The **best practice** is to extract business logic to a dedicated service:

```csharp
namespace LostArkGuild.Services;

public interface IEmailProcessingService
{
    Task ProcessPendingEmailsAsync();
}

public class EmailProcessingService : IEmailProcessingService
{
    private readonly IEmailRepository _emailRepository;
    private readonly ILogger<EmailProcessingService> _logger;

    public EmailProcessingService(IEmailRepository emailRepository, ILogger<EmailProcessingService> logger)
    {
        _emailRepository = emailRepository;
        _logger = logger;
    }

    public async Task ProcessPendingEmailsAsync()
    {
        // All business logic here
        var emails = await _emailRepository.GetPendingAsync();
        // Process emails...
    }
}
```

```csharp
public class EmailJob : IJob
{
    private readonly IEmailProcessingService _emailService;
    private readonly ILogger<EmailJob> _logger;

    public EmailJob(IEmailProcessingService emailService, ILogger<EmailJob> logger)
    {
        _emailService = emailService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting email processing job");
        
        try
        {
            await _emailService.ProcessPendingEmailsAsync();
            _logger.LogInformation("Email processing completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email processing failed");
            throw;
        }
    }
}
```

### Summary

- **Small jobs**: `DoWork()` method is fine
- **Complex jobs**: Extract to dedicated service classes
- **Always**: Keep Quartz concerns (logging, error handling) separate from business logic
- **Result**: Better testability, reusability, and maintainability