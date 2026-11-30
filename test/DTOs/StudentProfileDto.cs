using System.ComponentModel.DataAnnotations;

namespace MyFirstWebAPI.DTOs
{
    public class StudentProfileDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50)]
        public string name { get; set; } = string.Empty;

        public string? department { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string email { get; set; } = string.Empty;
    }
}
