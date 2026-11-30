using System.ComponentModel.DataAnnotations;

namespace MyFirstWebAPI.DTOs;

public sealed class CreateStudentDto : StudentProfileDto
{
    [Required]
    public required string Password { get; init; }
}
