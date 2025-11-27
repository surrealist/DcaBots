# DCA Bot Background Service - Quick Start Guide

## What Was Added

### 1. **DcaBotExecutor.cs** (`DcaBots.Services/DcaBotExecutor.cs`)
   - Service that contains the business logic for executing DCA bot trades
   - Queries the database for bots scheduled at a specific time
   - Handles the actual trading logic (currently a placeholder for you to implement)

### 2. **DcaBotSchedulerService.cs** (`DcaBots.Apis/Services/DcaBotSchedulerService.cs`)
   - Background service that runs continuously
   - Checks every minute for bots that need to execute
   - Creates proper service scopes to work with EF Core DbContext
   - Handles errors gracefully so one bot failure doesn't affect others

### 3. **Updated Program.cs**
   - Registered `DcaBotExecutor` as a scoped service
   - Registered `DcaBotSchedulerService` as a hosted service

## How It Works

```
Application Starts
       ↓
DcaBotSchedulerService starts in background
       ↓
Every 1 minute:
  1. Get current time (e.g., "09:00")
  2. Query database for active bots with matching time
  3. For each bot found:
     - Create a new service scope
     - Execute bot's DCA logic
     - Log results
  4. Wait 1 minute
  5. Repeat
```

## Testing the Scheduler

### Method 1: Create a Test Bot

1. Start your application
2. Create a user and bot via API:

```bash
# Create a user
curl -X POST http://localhost:5001/api/users \
  -H "Content-Type: application/json" \
  -d '{"name": "Test User"}'

# Note the userId from response, then create a bot
# Set the time to 1-2 minutes from now (e.g., if it's 14:30, set to "14:32")
curl -X POST http://localhost:5001/api/users/{userId}/bots \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test ETH Bot",
    "symbol": "ETH",
    "time": "14:32"
  }'
```

3. Watch the application logs - you should see execution logs when the time matches

### Method 2: Check Logs

Look for these log messages:

```
info: DcaBots.Apis.Services.DcaBotSchedulerService[0]
      DCA Bot Scheduler Service is starting

debug: DcaBots.Apis.Services.DcaBotSchedulerService[0]
      Checking for bots to execute at 09:00

info: DcaBots.Apis.Services.DcaBotSchedulerService[0]
      Found 1 bot(s) to execute at 09:00

info: DcaBots.Services.DcaBotExecutor[0]
      Executing DCA bot {BotId} (My ETH Bot) for symbol ETH
```

## Next Steps: Implement Trading Logic

The `DcaBotExecutor.ExecuteBotAsync()` method currently has placeholder code. You need to implement:

### 1. **Get Current Market Price**
```csharp
// Example: Call Bitkub API or other exchange
var currentPrice = await _exchangeClient.GetCurrentPriceAsync(bot.Symbol);
```

### 2. **Calculate Purchase Amount**
```csharp
var purchaseAmount = thbWallet.AvailableAmount;
var cryptoAmount = purchaseAmount / currentPrice;
```

### 3. **Execute the Trade**
```csharp
// Call exchange API to place order
var order = await _exchangeClient.PlaceBuyOrderAsync(
    symbol: bot.Symbol,
    amount: cryptoAmount
);
```

### 4. **Update Wallet Balances**
```csharp
thbWallet.Amount -= purchaseAmount;
thbWallet.AvailableAmount -= purchaseAmount;

cryptoWallet.Amount += cryptoAmount;
cryptoWallet.AvailableAmount += cryptoAmount;

await _db.SaveChangesAsync();
```

### 5. **Record Transaction History**
```csharp
var transaction = new Transaction
{
    BotId = bot.BotId,
    Type = TransactionType.Buy,
    Symbol = bot.Symbol,
    Amount = cryptoAmount,
    Price = currentPrice,
    TotalCost = purchaseAmount,
    Timestamp = DateTime.UtcNow
};
_db.Transactions.Add(transaction);
await _db.SaveChangesAsync();
```

## Configuration Options

You can add configuration to `appsettings.json`:

```json
{
  "DcaBotScheduler": {
    "CheckIntervalMinutes": 1,
    "Enabled": true
  }
}
```

Then read it in the service:

```csharp
public DcaBotSchedulerService(
    IServiceProvider serviceProvider,
    ILogger<DcaBotSchedulerService> logger,
    IConfiguration configuration)
{
    _serviceProvider = serviceProvider;
    _logger = logger;
    
    var intervalMinutes = configuration.GetValue<int>("DcaBotScheduler:CheckIntervalMinutes", 1);
    _checkInterval = TimeSpan.FromMinutes(intervalMinutes);
}
```

## Preventing Duplicate Executions

Currently, the service will execute a bot every minute if the time matches. To prevent this, you can:

### Option 1: Track Last Execution Date
Add a `LastExecutedAt` field to the `Bot` model:

```csharp
public DateTime? LastExecutedAt { get; set; }
```

Then update the query:

```csharp
public async Task<List<Bot>> GetBotsToExecuteAsync(string currentTime)
{
    var today = DateTime.Today;
    
    return await _db.Bots
        .Where(b => 
            b.Status == BotStatus.Active && 
            b.Time == currentTime &&
            (b.LastExecutedAt == null || b.LastExecutedAt.Value.Date < today))
        .ToListAsync();
}
```

And update after execution:

```csharp
bot.LastExecutedAt = DateTime.UtcNow;
await _db.SaveChangesAsync();
```

### Option 2: Create Execution History Table
Create a separate table to track all executions:

```csharp
public class BotExecution
{
    public Guid Id { get; set; }
    public Guid BotId { get; set; }
    public DateTime ExecutedAt { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}
```

## Monitoring

### Health Check
Add a health check to verify the scheduler is running:

```csharp
// In Program.cs
builder.Services.AddHealthChecks()
    .AddCheck<DcaBotSchedulerHealthCheck>("dca_scheduler");

// Create DcaBotSchedulerHealthCheck.cs
public class DcaBotSchedulerHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // Check if scheduler is running
        return Task.FromResult(HealthCheckResult.Healthy("Scheduler is running"));
    }
}
```

### Logging
The service already includes comprehensive logging. Make sure to configure logging levels in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "DcaBots.Apis.Services.DcaBotSchedulerService": "Debug",
      "DcaBots.Services.DcaBotExecutor": "Information"
    }
  }
}
```

## Troubleshooting

### Service Not Starting
- Check application logs for errors
- Verify all dependencies are registered
- Ensure DbContext is properly configured

### Bots Not Executing
- Verify bot status is "Active"
- Check bot time format is "HH:mm" (24-hour format)
- Look for error logs
- Verify database connection

### Multiple Executions
- Implement one of the duplicate prevention strategies above
- Check system time is correct
- Verify time zone settings

## Production Considerations

1. **Time Zones**: Be aware of server time zone vs. user time zone
2. **High Availability**: If running multiple instances, implement distributed locking
3. **Error Handling**: Consider retry logic for transient failures
4. **Monitoring**: Set up alerts for failed executions
5. **Performance**: Monitor database query performance as bot count grows
