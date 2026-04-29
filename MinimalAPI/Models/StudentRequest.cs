using System.ComponentModel.DataAnnotations;

namespace MinimalAPI.Models;

public record StudentRequest
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; init; } = string.Empty;

    [MaxLength(50)]
    public string? MiddleName { get; init; }

    [Required]
    [MaxLength(50)]
    public string LastName { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Range(1, 12)]
    public int Grade { get; init; }

    [Required]
    [MaxLength(100)]
    public string SchoolName { get; init; } = string.Empty;
}
