namespace DcaBots.Apis.DTOs;

public record CreateBotResponse
{
    public Guid BotId { get; init; }
    public string Name { get; init; } = null!;
    public string Symbol { get; init; } = null!;
    public decimal Amount { get; init; }
}
