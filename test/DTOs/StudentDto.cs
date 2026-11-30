namespace MyFirstWebAPI.DTOs
{
    public class StudentDto
    {
        public Guid id { get; set; }
        public string name { get; set; } = string.Empty;
        public string? department { get; set; }
        public string email { get; set; } = string.Empty;
    }
}
