namespace DcaBots.Apis.DTOs;

using System.ComponentModel.DataAnnotations;

public record CreateBotRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = null!;

    [Required]
    [MaxLength(10)]
    public string Symbol { get; init; } = null!;

    [Required]
    [MaxLength(100)]
    public string Time { get; init; } = null!;

    [Required]
    public decimal Amount { get; init; }
}
