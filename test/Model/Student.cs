using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyFirstWebAPI.Model
{
    [Table("students")]
    public class Student
    {
        [Key]
        [Column("id")]
        public Guid id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, ErrorMessage = "Name can have at most 50 characters")]
        [Column("name")]
        public string name { get; set; } = string.Empty;

        [Column("department")]
        public string? department { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [Column("email")]
        public string email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password hash is required")]
        [StringLength(256, ErrorMessage = "Password hash can have at most 256 characters")]
        [Column("password")]
        public string passwordHash { get; set; } = string.Empty;
    }
}
