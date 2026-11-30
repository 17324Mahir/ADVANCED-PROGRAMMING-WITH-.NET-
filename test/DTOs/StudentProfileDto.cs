using System.ComponentModel.DataAnnotations;

namespace MyFirstWebAPI.DTOs;

public class StudentProfileDto
{
    [Required, StringLength(50)]
    public required string Name { get; init; }

    public string? Department { get; init; }

    [Required, EmailAddress]
    public required string Email { get; init; }
}
