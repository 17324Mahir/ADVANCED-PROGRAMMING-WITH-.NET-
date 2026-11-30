using Microsoft.AspNetCore.Mvc;
using MyFirstWebAPI.DTOs;
using MyFirstWebAPI.EF;

namespace MyFirstWebAPI.Controllers
{
    [Route("Student")]
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        [HttpGet("Index")]
        public IActionResult Index()
        {
            var students = _context.Students
                .OrderBy(s => s.name)
                .ThenBy(s => s.id)
                .Select(s => new StudentDto
                {
                    id = s.id,
                    name = s.name,
                    department = s.department,
                    email = s.email
                })
                .ToList();

            return View(students);
        }

        [HttpPost("Update/{id:guid}")]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromRoute] Guid id)
        {
            var student = _context.Students.FirstOrDefault(s => s.id == id);
            if (student == null)
            {
                return NotFound();
            }

            student.department = "CNCS";
            _context.Entry(student).Property(s => s.department).IsModified = true;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost("Delete/{id:guid}")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromRoute] Guid id)
        {
            var student = _context.Students.FirstOrDefault(s => s.id == id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
