# DcaBots API Design

## Overview

This document outlines the RESTful API endpoints for the DcaBots application. The API follows REST conventions and uses minimal APIs in ASP.NET Core.

## Base URL

```
https://localhost:5001/api
```

---

## Users API

### 1. Create a New User

Creates a new user and automatically creates a THB wallet with zero balance.

**Endpoint:** `POST /api/users`

**Request Body:**
```json
{
  "name": "John Doe"
}
```

**Response:** `201 Created`
```json
{
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "John Doe",
  "createdAt": "2025-11-27T13:04:48Z"
}
```

**Business Logic:**
- Create user record
- Create a THB wallet with `amount: 0.00` and `availableAmount: 0.00`

---

### 2. List All Users

Retrieves a list of all users.

**Endpoint:** `GET /api/users`

**Query Parameters:**
- `page` (optional): Page number (default: 1)
- `pageSize` (optional): Items per page (default: 20)

**Response:** `200 OK`
```json
{
  "users": [
    {
      "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "name": "John Doe",
      "botCount": 3
    }
  ],
  "totalCount": 1,
  "page": 1,
  "pageSize": 20
}
```

---

### 3. Get User Info

Retrieves basic information about a specific user.

**Endpoint:** `GET /api/users/{userId}`

**Response:** `200 OK`
```json
{
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "John Doe",
  "botCount": 3,
  "createdAt": "2025-11-27T13:04:48Z"
}
```

**Error Response:** `404 Not Found`
```json
{
  "error": "User not found"
}
```

---

### 4. Remove a User

Deletes a user. Not allowed if the user has any bots.

**Endpoint:** `DELETE /api/users/{userId}`

**Response:** `204 No Content`

**Error Responses:**

`400 Bad Request` (if user has bots)
```json
{
  "error": "Cannot delete user with existing bots",
  "botCount": 3
}
```

`404 Not Found`
```json
{
  "error": "User not found"
}
```

**Business Logic:**
- Check if user has any bots
- If bots exist, return 400 error
- If no bots, delete user and associated wallets

---

## Bots API

### 1. Create a DCA Bot

Creates a new DCA bot for a user and automatically creates virtual wallets.

**Endpoint:** `POST /api/users/{userId}/bots`

**Request Body:**
```json
{
  "name": "My ETH Bot",
  "symbol": "ETH",
  "time": "09:00"
}
```

**Response:** `201 Created`
```json
{
  "botId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "name": "My ETH Bot",
  "symbol": "ETH",
  "time": "09:00",
  "status": "Active",
  "ownerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "createdAt": "2025-11-27T13:04:48Z"
}
```

**Error Response:** `404 Not Found`
```json
{
  "error": "User not found"
}
```

**Business Logic:**
- Validate user exists
- Create bot record
- Create virtual wallet for THB with `amount: 0.00` and `availableAmount: 0.00`
- Create virtual wallet for target currency (e.g., ETH) with `amount: 0.00` and `availableAmount: 0.00`

---

### 2. List User's Bots

Retrieves all bots belonging to a specific user.

**Endpoint:** `GET /api/users/{userId}/bots`

**Query Parameters:**
- `status` (optional): Filter by status (Active, Paused, Killed)

**Response:** `200 OK`
```json
{
  "bots": [
    {
      "botId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
      "name": "My ETH Bot",
      "symbol": "ETH",
      "time": "09:00",
      "status": "Active"
    },
    {
      "botId": "8d0f7780-8536-51ef-c05c-f18gd2g01bf8",
      "name": "My BTC Bot",
      "symbol": "BTC",
      "time": "12:00",
      "status": "Paused"
    }
  ],
  "totalCount": 2
}
```

---

### 3. Get Bot Detail

Retrieves detailed information about a specific bot.

**Endpoint:** `GET /api/users/{userId}/bots/{botId}`

**Response:** `200 OK`
```json
{
  "botId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "name": "My ETH Bot",
  "symbol": "ETH",
  "time": "09:00",
  "status": "Active",
  "ownerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "createdAt": "2025-11-27T13:04:48Z",
  "wallets": [
    {
      "walletId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      "currency": "THB",
      "amount": 1000.00,
      "availableAmount": 800.00
    },
    {
      "walletId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
      "currency": "ETH",
      "amount": 0.5,
      "availableAmount": 0.5
    }
  ]
}
```

**Error Responses:**

`404 Not Found` (user not found)
```json
{
  "error": "User not found"
}
```

`404 Not Found` (bot not found or doesn't belong to user)
```json
{
  "error": "Bot not found"
}
```

---

### 4. Pause a Bot

Pauses an active bot.

**Endpoint:** `PATCH /api/users/{userId}/bots/{botId}/pause`

**Response:** `200 OK`
```json
{
  "botId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "status": "Paused",
  "updatedAt": "2025-11-27T13:04:48Z"
}
```

**Error Responses:**

`404 Not Found`
```json
{
  "error": "Bot not found"
}
```

`400 Bad Request` (if bot is already paused or killed)
```json
{
  "error": "Bot is not in Active status",
  "currentStatus": "Paused"
}
```

---

### 5. Kill a Bot

Permanently kills a bot (sets status to Killed).

**Endpoint:** `PATCH /api/users/{userId}/bots/{botId}/kill`

**Response:** `200 OK`
```json
{
  "botId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "status": "Killed",
  "updatedAt": "2025-11-27T13:04:48Z"
}
```

**Error Responses:**

`404 Not Found`
```json
{
  "error": "Bot not found"
}
```

`400 Bad Request` (if bot is already killed)
```json
{
  "error": "Bot is already killed"
}
```

---

## Wallets API

### 1. Get User's Wallet

Retrieves a specific wallet for a user by currency.

**Endpoint:** `GET /api/users/{userId}/wallets/{currency}`

**Response:** `200 OK`
```json
{
  "walletId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "currency": "THB",
  "amount": 10000.00,
  "availableAmount": 8500.00
}
```

**Error Response:** `404 Not Found`
```json
{
  "error": "Wallet not found"
}
```

---

### 2. List User's Wallets

Retrieves all wallets belonging to a user.

**Endpoint:** `GET /api/users/{userId}/wallets`

**Response:** `200 OK`
```json
{
  "wallets": [
    {
      "walletId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
      "currency": "THB",
      "amount": 10000.00,
      "availableAmount": 8500.00
    },
    {
      "walletId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
      "currency": "ETH",
      "amount": 2.5,
      "availableAmount": 2.5
    },
    {
      "walletId": "c3d4e5f6-a7b8-9012-cdef-123456789012",
      "currency": "BTC",
      "amount": 0.1,
      "availableAmount": 0.05
    }
  ],
  "totalCount": 3
}
```

---

### 3. Transfer Between Wallets

Transfers funds between wallets (same user or different users).

**Endpoint:** `POST /api/wallets/transfer`

**Request Body:**
```json
{
  "fromWalletId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "toWalletId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
  "amount": 1000.00
}
```

**Response:** `200 OK`
```json
{
  "transactionId": "tx_9f8e7d6c-5b4a-3210-fedc-ba9876543210",
  "fromWallet": {
    "walletId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "currency": "THB",
    "newAmount": 9000.00,
    "newAvailableAmount": 7500.00
  },
  "toWallet": {
    "walletId": "b2c3d4e5-f6a7-8901-bcde-f12345678901",
    "currency": "THB",
    "newAmount": 1000.00,
    "newAvailableAmount": 1000.00
  },
  "transferredAmount": 1000.00,
  "timestamp": "2025-11-27T13:04:48Z"
}
```

**Error Responses:**

`400 Bad Request` (insufficient funds)
```json
{
  "error": "Insufficient available balance",
  "availableAmount": 500.00,
  "requestedAmount": 1000.00
}
```

`400 Bad Request` (currency mismatch)
```json
{
  "error": "Currency mismatch between wallets",
  "fromCurrency": "THB",
  "toCurrency": "ETH"
}
```

`404 Not Found`
```json
{
  "error": "Wallet not found"
}
```

**Business Logic:**
- Validate both wallets exist
- Validate currencies match
- Check sufficient available balance in source wallet
- Deduct from source wallet's `amount` and `availableAmount`
- Add to destination wallet's `amount` and `availableAmount`
- Use database transaction to ensure atomicity

---

## Wallet Model

```csharp
public class Wallet
{
    public Guid Id { get; set; }
    public string Currency { get; set; } // e.g., "THB", "ETH", "BTC"
    public decimal Amount { get; set; }
    public decimal AvailableAmount { get; set; }
    
    // Relationship properties
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    
    public Guid? BotId { get; set; }
    public Bot? Bot { get; set; }
}
```

### Wallet Structure Notes

- **User Wallets (Physical)**: Each user has physical wallets for each currency they own. The main wallet is THB, which is automatically created when a user is created.
- **Bot Wallets (Virtual)**: Each bot has exactly two virtual wallets:
  - One THB wallet (for funding DCA purchases)
  - One target currency wallet (e.g., ETH, BTC) for holding purchased crypto
- **Time Format**: The `time` field in bots uses 24-hour format (HH:mm), e.g., "09:00", "13:45", "05:30". This represents the daily execution time for the DCA task.

---

## Program.cs Setup

Here's how to set up the endpoints in `Program.cs` using Minimal APIs:

```csharp
using DcaBots.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDb>(options =>
{
    options.UseNpgsql(connectionString, o =>
    {
        o.MigrationsHistoryTable("__efmigrationshistory");
    }).UseSnakeCaseNamingConvention();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// ===== USER ENDPOINTS =====

// Create user
app.MapPost("/api/users", async (CreateUserRequest request, AppDb db) =>
{
    var user = new User { Name = request.Name };
    db.Users.Add(user);
    
    // Create THB wallet
    var wallet = new Wallet 
    { 
        UserId = user.UserId,
        Currency = "THB",
        Amount = 0,
        AvailableAmount = 0
    };
    db.Wallets.Add(wallet);
    
    await db.SaveChangesAsync();
    
    return Results.Created($"/api/users/{user.UserId}", new
    {
        user.UserId,
        user.Name,
        CreatedAt = DateTime.UtcNow
    });
});

// List users
app.MapGet("/api/users", async (AppDb db, int page = 1, int pageSize = 20) =>
{
    var users = await db.Users
        .Include(u => u.Bots)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(u => new
        {
            u.UserId,
            u.Name,
            BotCount = u.Bots.Count
        })
        .ToListAsync();
    
    var totalCount = await db.Users.CountAsync();
    
    return Results.Ok(new { Users = users, TotalCount = totalCount, Page = page, PageSize = pageSize });
});

// Get user info
app.MapGet("/api/users/{userId:guid}", async (Guid userId, AppDb db) =>
{
    var user = await db.Users
        .Include(u => u.Bots)
        .FirstOrDefaultAsync(u => u.UserId == userId);
    
    if (user == null)
        return Results.NotFound(new { Error = "User not found" });
    
    return Results.Ok(new
    {
        user.UserId,
        user.Name,
        BotCount = user.Bots.Count,
        CreatedAt = DateTime.UtcNow // Add timestamp field to User model
    });
});

// Delete user
app.MapDelete("/api/users/{userId:guid}", async (Guid userId, AppDb db) =>
{
    var user = await db.Users
        .Include(u => u.Bots)
        .FirstOrDefaultAsync(u => u.UserId == userId);
    
    if (user == null)
        return Results.NotFound(new { Error = "User not found" });
    
    if (user.Bots.Any())
        return Results.BadRequest(new { Error = "Cannot delete user with existing bots", BotCount = user.Bots.Count });
    
    db.Users.Remove(user);
    await db.SaveChangesAsync();
    
    return Results.NoContent();
});

// ===== BOT ENDPOINTS =====

// Create bot
app.MapPost("/api/users/{userId:guid}/bots", async (Guid userId, CreateBotRequest request, AppDb db) =>
{
    var user = await db.Users.FindAsync(userId);
    if (user == null)
        return Results.NotFound(new { Error = "User not found" });
    
    var bot = new Bot
    {
        Name = request.Name,
        Symbol = request.Symbol,
        Time = request.Time,
        OwnerId = userId,
        Status = BotStatus.Active
    };
    db.Bots.Add(bot);
    
    // Create virtual wallets for bot
    var thbWallet = new Wallet { BotId = bot.BotId, Currency = "THB", Amount = 0, AvailableAmount = 0 };
    var cryptoWallet = new Wallet { BotId = bot.BotId, Currency = request.Symbol, Amount = 0, AvailableAmount = 0 };
    db.Wallets.AddRange(thbWallet, cryptoWallet);
    
    await db.SaveChangesAsync();
    
    return Results.Created($"/api/users/{userId}/bots/{bot.BotId}", new
    {
        bot.BotId,
        bot.Name,
        bot.Symbol,
        bot.Time,
        bot.Status,
        bot.OwnerId,
        CreatedAt = DateTime.UtcNow
    });
});

// List user's bots
app.MapGet("/api/users/{userId:guid}/bots", async (Guid userId, AppDb db, string? status = null) =>
{
    var query = db.Bots.Where(b => b.OwnerId == userId);
    
    if (!string.IsNullOrEmpty(status) && Enum.TryParse<BotStatus>(status, out var botStatus))
        query = query.Where(b => b.Status == botStatus);
    
    var bots = await query
        .Select(b => new
        {
            b.BotId,
            b.Name,
            b.Symbol,
            b.Time,
            b.Status
        })
        .ToListAsync();
    
    return Results.Ok(new { Bots = bots, TotalCount = bots.Count });
});

// Get bot detail
app.MapGet("/api/users/{userId:guid}/bots/{botId:guid}", async (Guid userId, Guid botId, AppDb db) =>
{
    var bot = await db.Bots
        .Include(b => b.Wallets)
        .FirstOrDefaultAsync(b => b.BotId == botId && b.OwnerId == userId);
    
    if (bot == null)
        return Results.NotFound(new { Error = "Bot not found" });
    
    return Results.Ok(new
    {
        bot.BotId,
        bot.Name,
        bot.Symbol,
        bot.Time,
        bot.Status,
        bot.OwnerId,
        CreatedAt = DateTime.UtcNow,
        Wallets = bot.Wallets.Select(w => new
        {
            w.Id,
            w.Currency,
            w.Amount,
            w.AvailableAmount
        })
    });
});

// Pause bot
app.MapPatch("/api/users/{userId:guid}/bots/{botId:guid}/pause", async (Guid userId, Guid botId, AppDb db) =>
{
    var bot = await db.Bots.FirstOrDefaultAsync(b => b.BotId == botId && b.OwnerId == userId);
    
    if (bot == null)
        return Results.NotFound(new { Error = "Bot not found" });
    
    if (bot.Status != BotStatus.Active)
        return Results.BadRequest(new { Error = "Bot is not in Active status", CurrentStatus = bot.Status.ToString() });
    
    bot.Status = BotStatus.Paused;
    await db.SaveChangesAsync();
    
    return Results.Ok(new { bot.BotId, bot.Status, UpdatedAt = DateTime.UtcNow });
});

// Kill bot
app.MapPatch("/api/users/{userId:guid}/bots/{botId:guid}/kill", async (Guid userId, Guid botId, AppDb db) =>
{
    var bot = await db.Bots.FirstOrDefaultAsync(b => b.BotId == botId && b.OwnerId == userId);
    
    if (bot == null)
        return Results.NotFound(new { Error = "Bot not found" });
    
    if (bot.Status == BotStatus.Killed)
        return Results.BadRequest(new { Error = "Bot is already killed" });
    
    bot.Status = BotStatus.Killed;
    await db.SaveChangesAsync();
    
    return Results.Ok(new { bot.BotId, bot.Status, UpdatedAt = DateTime.UtcNow });
});

// ===== WALLET ENDPOINTS =====

// Get user's wallet by currency
app.MapGet("/api/users/{userId:guid}/wallets/{currency}", async (Guid userId, string currency, AppDb db) =>
{
    var wallet = await db.Wallets
        .FirstOrDefaultAsync(w => w.UserId == userId && w.Currency == currency);
    
    if (wallet == null)
        return Results.NotFound(new { Error = "Wallet not found" });
    
    return Results.Ok(new
    {
        WalletId = wallet.Id,
        wallet.UserId,
        wallet.Currency,
        wallet.Amount,
        wallet.AvailableAmount
    });
});

// List user's wallets
app.MapGet("/api/users/{userId:guid}/wallets", async (Guid userId, AppDb db) =>
{
    var wallets = await db.Wallets
        .Where(w => w.UserId == userId)
        .Select(w => new
        {
            WalletId = w.Id,
            w.Currency,
            w.Amount,
            w.AvailableAmount
        })
        .ToListAsync();
    
    return Results.Ok(new { Wallets = wallets, TotalCount = wallets.Count });
});

// Transfer between wallets
app.MapPost("/api/wallets/transfer", async (TransferRequest request, AppDb db) =>
{
    using var transaction = await db.Database.BeginTransactionAsync();
    
    try
    {
        var fromWallet = await db.Wallets.FindAsync(request.FromWalletId);
        var toWallet = await db.Wallets.FindAsync(request.ToWalletId);
        
        if (fromWallet == null || toWallet == null)
            return Results.NotFound(new { Error = "Wallet not found" });
        
        if (fromWallet.Currency != toWallet.Currency)
            return Results.BadRequest(new { Error = "Currency mismatch between wallets", FromCurrency = fromWallet.Currency, ToCurrency = toWallet.Currency });
        
        if (fromWallet.AvailableAmount < request.Amount)
            return Results.BadRequest(new { Error = "Insufficient available balance", AvailableAmount = fromWallet.AvailableAmount, RequestedAmount = request.Amount });
        
        fromWallet.Amount -= request.Amount;
        fromWallet.AvailableAmount -= request.Amount;
        
        toWallet.Amount += request.Amount;
        toWallet.AvailableAmount += request.Amount;
        
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        
        return Results.Ok(new
        {
            TransactionId = $"tx_{Guid.NewGuid()}",
            FromWallet = new
            {
                WalletId = fromWallet.Id,
                fromWallet.Currency,
                NewAmount = fromWallet.Amount,
                NewAvailableAmount = fromWallet.AvailableAmount
            },
            ToWallet = new
            {
                WalletId = toWallet.Id,
                toWallet.Currency,
                NewAmount = toWallet.Amount,
                NewAvailableAmount = toWallet.AvailableAmount
            },
            TransferredAmount = request.Amount,
            Timestamp = DateTime.UtcNow
        });
    }
    catch
    {
        await transaction.RollbackAsync();
        throw;
    }
});

app.Run();

// Request DTOs
record CreateUserRequest(string Name);
record CreateBotRequest(string Name, string Symbol, string Time);
record TransferRequest(Guid FromWalletId, Guid ToWalletId, decimal Amount);
```

---

## Next Steps

1. **Update Models**: Add the `Wallet` model properties and relationships to `User` and `Bot`
2. **Update AppDb**: Add `DbSet<Wallet>` to `AppDb.cs`
3. **Create Migration**: Run `dotnet ef migrations add AddWallets`
4. **Apply Migration**: Run `dotnet ef database update`
5. **Test Endpoints**: Use tools like Postman or Swagger UI to test the API

---

## Notes

- All endpoints return JSON responses
- Use proper HTTP status codes (200, 201, 204, 400, 404)
- Implement proper error handling and validation
- Consider adding authentication/authorization in the future
- Consider adding logging and monitoring
- The `AvailableAmount` field allows for reserved/locked funds (e.g., pending orders)
