namespace DcaBots.Models;

using System.ComponentModel.DataAnnotations;

public class Wallet
{
    public Guid WalletId { get; set; }

    /// <summary>
    /// Currency symbol (e.g. BTC, ETH, THB)
    /// </summary> 
    [MaxLength(20)]
    public string Symbol { get; set; } = null!;

    public decimal Amount { get; set; } = 0m;
    public decimal AvailableAmount { get; set; } = 0.0m;
}

 