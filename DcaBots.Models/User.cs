namespace DcaBots.Models;

using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public Guid UserId { get; set; }
    public string Name { get; set; } = "Noname";

    // relationship property
    public ICollection<Bot> Bots { get; set; } = new HashSet<Bot>();
    public ICollection<Wallet> Wallets { get; set; } = new HashSet<Wallet>();
}

 