# .NET Background Service for DCA Bot Scheduler

## Overview

A **Background Service** in .NET is a long-running task that runs independently of HTTP requests. It's perfect for executing scheduled tasks like running DCA (Dollar Cost Averaging) bots at specific times daily.

## How Background Services Work

### Key Concepts

1. **IHostedService Interface**: The base interface for background tasks in ASP.NET Core
2. **BackgroundService Class**: An abstract class that implements `IHostedService` and provides a simpler way to create long-running background tasks
3. **Dependency Injection**: Background services are registered in the DI container and can inject scoped services
4. **Application Lifetime**: Background services start when the application starts and stop when it shuts down

### Lifecycle

```
Application Start → StartAsync() → ExecuteAsync() runs continuously → StopAsync() → Application Stop
```

## Implementation Approaches

### Approach 1: Timer-Based Execution (Recommended for Daily Tasks)

This approach uses a timer to check every minute if it's time to execute the DCA bot.

**Pros:**
- Simple to implement
- Reliable for daily scheduled tasks
- Easy to debug
- Low resource usage

**Cons:**
- Not suitable for very precise timing (sub-second accuracy)
- Runs continuously even when idle

### Approach 2: Quartz.NET (For Complex Scheduling)

A full-featured job scheduling library with cron expressions.

**Pros:**
- Very flexible scheduling (cron expressions)
- Built-in persistence
- Distributed execution support
- Retry mechanisms

**Cons:**
- More complex setup
- Overkill for simple daily tasks
- Additional dependency

### Approach 3: Hangfire (For Background Jobs with UI)

A background job processing framework with a built-in dashboard.

**Pros:**
- Web-based dashboard
- Persistent storage
- Retry logic
- Recurring jobs support

**Cons:**
- Requires database setup
- More heavyweight
- Additional complexity

## Recommended Solution: Custom Background Service with Timer

For your DCA bot use case, a custom background service with a timer is the best choice because:

1. **Simplicity**: Easy to understand and maintain
2. **Control**: Full control over execution logic
3. **Integration**: Works seamlessly with your existing EF Core setup
4. **Performance**: Minimal overhead

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    ASP.NET Core Application                  │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌────────────────────────────────────────────────────┐     │
│  │         DcaBotSchedulerService                      │     │
│  │         (BackgroundService)                         │     │
│  │                                                      │     │
│  │  • Runs continuously                                │     │
│  │  • Checks every minute for bots to execute          │     │
│  │  • Creates scoped service for DB access             │     │
│  │                                                      │     │
│  └────────────────┬───────────────────────────────────┘     │
│                   │                                           │
│                   │ Creates Scope                             │
│                   ▼                                           │
│  ┌────────────────────────────────────────────────────┐     │
│  │         Scoped Services                             │     │
│  │                                                      │     │
│  │  • AppDb (EF Core DbContext)                        │     │
│  │  • DcaBotExecutor (Business Logic)                  │     │
│  │  • External API Clients (Bitkub, etc.)              │     │
│  │                                                      │     │
│  └────────────────┬───────────────────────────────────┘     │
│                   │                                           │
│                   │ Queries & Updates                         │
│                   ▼                                           │
│  ┌────────────────────────────────────────────────────┐     │
│  │         PostgreSQL Database                         │     │
│  │                                                      │     │
│  │  • Users, Bots, Wallets                             │     │
│  │  • Transaction History                              │     │
│  │                                                      │     │
│  └────────────────────────────────────────────────────┘     │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

## Key Implementation Details

### 1. Service Scoping

Background services are **singletons**, but EF Core DbContext should be **scoped**. To resolve this:

```csharp
using (var scope = _serviceProvider.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDb>();
    // Use dbContext here
}
```

### 2. Time Comparison

Bots have a `time` field (e.g., "09:00"). The service compares this with the current time:

```csharp
var currentTime = DateTime.Now.ToString("HH:mm");
var botsToExecute = await db.Bots
    .Where(b => b.Status == BotStatus.Active && b.Time == currentTime)
    .ToListAsync();
```

### 3. Preventing Duplicate Executions

To prevent running the same bot multiple times in the same minute:

- Track last execution time in database
- Use a distributed lock (Redis) for multi-instance deployments
- Or simply check if already executed today

### 4. Error Handling

Each bot execution should be wrapped in try-catch to prevent one failure from affecting others:

```csharp
foreach (var bot in botsToExecute)
{
    try
    {
        await ExecuteBotAsync(bot);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to execute bot {BotId}", bot.BotId);
    }
}
```

### 5. Graceful Shutdown

The service should handle cancellation tokens properly:

```csharp
protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    while (!stoppingToken.IsCancellationRequested)
    {
        await DoWorkAsync();
        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
    }
}
```

## Testing Strategy

1. **Unit Tests**: Test the bot execution logic separately
2. **Integration Tests**: Test with a test database
3. **Manual Testing**: Temporarily set bot time to current time + 1 minute
4. **Logging**: Add comprehensive logging to track executions

## Monitoring & Observability

1. **Logging**: Log every bot execution attempt
2. **Metrics**: Track success/failure rates
3. **Health Checks**: Add health check endpoint to verify service is running
4. **Alerts**: Set up alerts for failed executions

## Example Daily Execution Flow

```
08:59:00 - Service checks, no bots scheduled
09:00:00 - Service finds Bot A (time: "09:00"), executes DCA purchase
09:01:00 - Service checks, Bot A already executed today, skips
12:00:00 - Service finds Bot B (time: "12:00"), executes DCA purchase
...
Next Day 09:00:00 - Service finds Bot A again, executes new DCA purchase
```

## Configuration Options

Add these to `appsettings.json`:

```json
{
  "DcaBotScheduler": {
    "CheckIntervalSeconds": 60,
    "EnableScheduler": true,
    "TimeZone": "Asia/Bangkok"
  }
}
```

## Deployment Considerations

### Single Instance
- Simple, works out of the box
- Risk: If instance goes down, bots won't execute

### Multiple Instances
- Need distributed locking (Redis, SQL Server)
- Prevents duplicate executions
- High availability

### Kubernetes/Container
- Use health checks
- Set appropriate resource limits
- Consider using CronJobs for simpler scheduling

## Next Steps

1. Implement `DcaBotSchedulerService` class
2. Create `DcaBotExecutor` service for business logic
3. Register services in `Program.cs`
4. Add logging and error handling
5. Test with a sample bot
6. Deploy and monitor

## References

- [Background tasks with hosted services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services)
- [Implement background tasks in microservices](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/multi-container-microservice-net-applications/background-tasks-with-ihostedservice)
