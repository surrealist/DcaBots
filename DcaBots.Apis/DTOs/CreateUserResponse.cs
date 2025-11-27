namespace DcaBots.Apis.DTOs;

public record CreateUserResponse
{
    public Guid UserId { get; init; }
    public string Name { get; init; } = null!;
}
