using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstWebAPI.DTOs;
using MyFirstWebAPI.EF;
using MyFirstWebAPI.Models;

namespace MyFirstWebAPI.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsApiController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<StudentListItem>>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Students
            .OrderBy(student => student.Name)
            .ThenBy(student => student.Id)
            .Select(StudentListItem.Projection)
            .ToListAsync(cancellationToken);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StudentListItem>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var student = await context.Students
            .Where(student => student.Id == id)
            .Select(StudentListItem.Projection)
            .SingleOrDefaultAsync(cancellationToken);

        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentListItem>> Create(CreateStudentDto input, CancellationToken cancellationToken)
    {
        var student = new Student
        {
            Id = Guid.NewGuid(),
            Name = input.Name.Trim(),
            Department = input.Department?.Trim(),
            Email = input.Email.Trim(),
            PasswordHash = string.Empty
        };
        student.PasswordHash = new PasswordHasher<Student>().HashPassword(student, input.Password);

        context.Students.Add(student);
        await context.SaveChangesAsync(cancellationToken);

        var result = new StudentListItem(student.Id, student.Name, student.Department, student.Email);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, StudentProfileDto input, CancellationToken cancellationToken)
    {
        var name = input.Name.Trim();
        var department = input.Department?.Trim();
        var email = input.Email.Trim();
        var updated = await context.Students
            .Where(student => student.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(student => student.Name, name)
                .SetProperty(student => student.Department, department)
                .SetProperty(student => student.Email, email), cancellationToken);

        return updated == 0 ? NotFound() : NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await context.Students
            .Where(student => student.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0 ? NotFound() : NoContent();
    }
}
