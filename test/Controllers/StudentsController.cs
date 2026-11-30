using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyFirstWebAPI.DTOs;
using MyFirstWebAPI.EF;
using MyFirstWebAPI.Model;

namespace MyFirstWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult getStudents()
        {
            var students = _context.Students
                .OrderBy(student => student.name)
                .ThenBy(student => student.id)
                .Select(student => new { student.id, student.name, student.department, student.email })
                .ToList();

            var studentDtos = new List<StudentDto>();
            foreach (var student in students)
            {
                studentDtos.Add(new StudentDto
                {
                    id = student.id,
                    name = student.name,
                    department = student.department,
                    email = student.email
                });
            }
            return Ok(studentDtos);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var student = _context.Students.FirstOrDefault(s => s.id == id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(ToStudentDto(student));
        }

        [HttpPost]
        public IActionResult Create(CreateStudentDto input)
        {
            var student = new Student
            {
                id = Guid.NewGuid(),
                name = input.name.Trim(),
                department = input.department?.Trim(),
                email = input.email.Trim()
            };
            var hasher = new PasswordHasher<Student>();
            student.passwordHash = hasher.HashPassword(student, input.password);

            _context.Students.Add(student);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = student.id }, ToStudentDto(student));
        }

        [HttpPatch("{id:guid}")]
        [HttpPut("{id:guid}")]
        public IActionResult Update(Guid id, StudentProfileDto input)
        {
            var student = _context.Students.FirstOrDefault(s => s.id == id);
            if (student == null)
            {
                return NotFound();
            }

            student.name = input.name.Trim();
            student.department = input.department?.Trim();
            student.email = input.email.Trim();
            _context.SaveChanges();
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            var student = _context.Students.FirstOrDefault(s => s.id == id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            _context.SaveChanges();
            return NoContent();
        }

        private static StudentDto ToStudentDto(Student student)
        {
            return new StudentDto
            {
                id = student.id,
                name = student.name,
                department = student.department,
                email = student.email
            };
        }
    }
}
