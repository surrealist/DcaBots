# Preventing Duplicate Bot Executions

## Problem

The background service checks every minute. If a bot is scheduled for "09:00", it will execute at:
- 09:00:00
- 09:00:15
- 09:00:30
- 09:00:45
- 09:01:00 (if still within the same minute)

This means the bot could execute multiple times per day!

## Solution: Add LastExecutedAt Field

### Step 1: Update the Bot Model

Add a `LastExecutedAt` property to track when the bot last ran:

```csharp
// DcaBots.Models/Bot.cs

namespace DcaBots.Models;

using System.ComponentModel.DataAnnotations;

public class Bot
{
    public Guid BotId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = null!;

    [MaxLength(20)]
    public string Symbol { get; set; } = null!;

    [MaxLength(100)]
    public string Time { get; set; } = null!;

    public BotStatus Status { get; set; } = BotStatus.Active;
    
    // NEW: Track last execution to prevent duplicates
    public DateTime? LastExecutedAt { get; set; }

    // relationship property
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public ICollection<Wallet> Wallets { get; set; } = new HashSet<Wallet>();
}
```

### Step 2: Create a Migration

Run these commands in the terminal:

```bash
# Navigate to the project directory
cd /Users/suthep/Documents/surrealist/courses/rest-dotnet-AYCAP/DcaBots

# Create migration
dotnet ef migrations add AddLastExecutedAtToBot --project DcaBots.Data --startup-project DcaBots.Apis

# Apply migration
dotnet ef database update --project DcaBots.Data --startup-project DcaBots.Apis
```

### Step 3: Update DcaBotExecutor

Modify the query to only get bots that haven't executed today:

```csharp
// DcaBots.Services/DcaBotExecutor.cs

using DcaBots.Data;
using DcaBots.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DcaBots.Services;

public class DcaBotExecutor
{
    private readonly AppDb _db;
    private readonly ILogger<DcaBotExecutor> _logger;

    public DcaBotExecutor(AppDb db, ILogger<DcaBotExecutor> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task ExecuteBotAsync(Bot bot)
    {
        _logger.LogInformation("Executing DCA bot {BotId} ({BotName}) for symbol {Symbol}", 
            bot.BotId, bot.Name, bot.Symbol);

        try
        {
            // Load bot's wallets
            var botWallets = await _db.Wallets
                .Where(w => w.BotId == bot.BotId)
                .ToListAsync();

            var thbWallet = botWallets.FirstOrDefault(w => w.Currency == "THB");
            var cryptoWallet = botWallets.FirstOrDefault(w => w.Currency == bot.Symbol);

            if (thbWallet == null || cryptoWallet == null)
            {
                _logger.LogError("Bot {BotId} is missing required wallets", bot.BotId);
                return;
            }

            if (thbWallet.AvailableAmount <= 0)
            {
                _logger.LogWarning("Bot {BotId} has insufficient THB balance: {Balance}", 
                    bot.BotId, thbWallet.AvailableAmount);
                return;
            }

            // TODO: Implement actual trading logic here
            _logger.LogInformation(
                "DCA execution for bot {BotId}: Would buy {Symbol} with {Amount} THB at current market price",
                bot.BotId, bot.Symbol, thbWallet.AvailableAmount);

            // UPDATE: Mark the bot as executed
            bot.LastExecutedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            _logger.LogInformation("Successfully executed DCA bot {BotId}", bot.BotId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing DCA bot {BotId}", bot.BotId);
            throw;
        }
    }

    public async Task<List<Bot>> GetBotsToExecuteAsync(string currentTime)
    {
        var today = DateTime.Today;
        
        // Only get bots that:
        // 1. Are active
        // 2. Have matching time
        // 3. Haven't been executed today (or never executed)
        return await _db.Bots
            .Where(b => 
                b.Status == BotStatus.Active && 
                b.Time == currentTime &&
                (b.LastExecutedAt == null || b.LastExecutedAt.Value.Date < today))
            .ToListAsync();
    }
}
```

## How It Works Now

1. **First Check (09:00:00)**
   - Bot found: `LastExecutedAt` is null or from yesterday
   - Bot executes
   - `LastExecutedAt` set to `2025-11-27 09:00:00`

2. **Second Check (09:00:15)**
   - Bot found in database
   - But `LastExecutedAt.Date == Today`
   - Bot is **skipped**

3. **Next Day (09:00:00)**
   - `LastExecutedAt.Date < Today`
   - Bot executes again

## Alternative: Execution History Table

For more detailed tracking, create a separate execution history:

### Create ExecutionHistory Model

```csharp
// DcaBots.Models/BotExecution.cs

namespace DcaBots.Models;

public class BotExecution
{
    public Guid Id { get; set; }
    public Guid BotId { get; set; }
    public Bot Bot { get; set; } = null!;
    
    public DateTime ExecutedAt { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    
    // Trading details
    public decimal? PurchaseAmount { get; set; }
    public decimal? CryptoAmount { get; set; }
    public decimal? Price { get; set; }
}
```

### Add to AppDb

```csharp
// DcaBots.Data/AppDb.cs

public DbSet<BotExecution> BotExecutions { get; set; }
```

### Update Executor

```csharp
public async Task ExecuteBotAsync(Bot bot)
{
    var execution = new BotExecution
    {
        BotId = bot.BotId,
        ExecutedAt = DateTime.UtcNow,
        Success = false
    };

    try
    {
        // ... trading logic ...
        
        execution.Success = true;
        execution.PurchaseAmount = purchaseAmount;
        execution.CryptoAmount = cryptoAmount;
        execution.Price = currentPrice;
        
        bot.LastExecutedAt = DateTime.UtcNow;
        _db.BotExecutions.Add(execution);
        await _db.SaveChangesAsync();
    }
    catch (Exception ex)
    {
        execution.Success = false;
        execution.ErrorMessage = ex.Message;
        _db.BotExecutions.Add(execution);
        await _db.SaveChangesAsync();
        throw;
    }
}
```

## Benefits of Execution History

1. **Audit Trail**: See all past executions
2. **Analytics**: Calculate average purchase price, total invested, etc.
3. **Debugging**: Track failures and errors
4. **Reporting**: Generate performance reports

## Testing

Create a test bot with time set to current time + 1 minute:

```bash
# If current time is 14:30, set bot time to 14:31
curl -X POST http://localhost:5001/api/users/{userId}/bots \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Bot",
    "symbol": "ETH",
    "time": "14:31"
  }'
```

Watch the logs:
- At 14:31:00 - Bot executes
- At 14:31:15 - Bot skipped (already executed today)
- At 14:31:30 - Bot skipped (already executed today)

## Summary

✅ **Simple Approach**: Add `LastExecutedAt` field to Bot model
✅ **Advanced Approach**: Create `BotExecution` history table
✅ **Both prevent duplicate executions**
✅ **History table provides better analytics and debugging**
