namespace DcaBots.Services;

using DcaBots.Data;
using DcaBots.Models;
using Microsoft.EntityFrameworkCore;

public class UserService
{
    private readonly AppDb _db;

    public UserService(AppDb db)
    {
        _db = db;
    }

    /// <summary>
    /// Creates a new user with initial THB and BTC wallets
    /// </summary>
    /// <param name="name">The name of the user</param>
    /// <returns>The created user with wallets</returns>
    public async Task<User> CreateUserAsync(string name)
    {
        // 1. Create new user with the provided name
        var newUser = new User
        {
            UserId = Guid.NewGuid(),
            Name = name,
        };

        // 2. Create a THB wallet with zero balance
        var newWalletTHB = new Wallet
        {
            WalletId = Guid.NewGuid(),
            Symbol = "THB",
            Amount = 0,
            AvailableAmount = 0,
        };

        // 3. Create a BTC wallet with zero balance
        var newWalletBTC = new Wallet
        {
            WalletId = Guid.NewGuid(),
            Symbol = "BTC",
            Amount = 0,
            AvailableAmount = 0,
        };

        // 4. Add wallets to user
        newUser.Wallets.Add(newWalletTHB);
        newUser.Wallets.Add(newWalletBTC);

        // 5. Save to database
        await _db.Users.AddAsync(newUser);
        await _db.SaveChangesAsync();

        return newUser;
    }

    public async Task<Bot> CreateBotAsync(Guid userId, string name, string symbol, decimal amount, string time)
    {
        var user = _db.Users
            .SingleOrDefault(u => u.UserId == userId);

        if (user == null)
        {
            throw new ArgumentException("User not found");
        }

        var newBot = new Bot {
            BotId = Guid.NewGuid(),
            Name = name,
            Time = time,
            Symbol = symbol,
            Amount = amount,
        };

        user.Bots.Add(newBot);

        // 2. Create a THB wallet with zero balance
        var newWalletTHB = new Wallet
        {
            WalletId = Guid.NewGuid(),
            Symbol = "THB",
            Amount = 0,
            AvailableAmount = 0,
        };

        // 3. Create a BTC wallet with zero balance
        var newWalletBTC = new Wallet
        {
            WalletId = Guid.NewGuid(),
            Symbol = "BTC",
            Amount = 0,
            AvailableAmount = 0,
        };

        // 4. Add wallets to user
        newBot.Wallets.Add(newWalletTHB);
        newBot.Wallets.Add(newWalletBTC);

        // 5. Save to database
        await _db.Bots.AddAsync(newBot);
        await _db.SaveChangesAsync();

        return newBot;
    }
    
}
