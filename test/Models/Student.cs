using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyFirstWebAPI.Models;

[Table("students")]
public class Student
{
    [Key, Column("id")]
    public Guid Id { get; set; }

    [Required, StringLength(50), Column("name")]
    public required string Name { get; set; }

    [Column("department")]
    public string? Department { get; set; }

    [Required, EmailAddress, Column("email")]
    public required string Email { get; set; }

    [Required, StringLength(256), Column("password")]
    public required string PasswordHash { get; set; }
}
