namespace DcaBots.Apis.DTOs;

using System.ComponentModel.DataAnnotations;

public record CreateUserRequest
{
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = null!;
}
