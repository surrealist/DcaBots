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

    public decimal Amount { get; set; } = 20m;

    public BotStatus Status { get; set; } = BotStatus.Active;

    // relationship property
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public ICollection<Wallet> Wallets { get; set; } = new HashSet<Wallet>();

}
