using System.ComponentModel.DataAnnotations;

namespace MyFirstWebAPI.DTOs
{
    public class CreateStudentDto : StudentProfileDto
    {
        [Required(ErrorMessage = "Password is required")]
        public string password { get; set; } = string.Empty;
    }
}
