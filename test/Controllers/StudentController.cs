using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstWebAPI.EF;
using MyFirstWebAPI.Models;

namespace MyFirstWebAPI.Controllers;

[Route("Student")]
public class StudentController(AppDbContext context) : Controller
{
    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var students = await context.Students
            .OrderBy(student => student.Name)
            .ThenBy(student => student.Id)
            .Select(StudentListItem.Projection)
            .ToListAsync(cancellationToken);

        return View(students);
    }

    [HttpPost("Update/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var updated = await context.Students
            .Where(student => student.Id == id)
            .ExecuteUpdateAsync(setters => setters.SetProperty(student => student.Department, "CNCS"), cancellationToken);

        return updated == 0 ? NotFound() : RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var deleted = await context.Students
            .Where(student => student.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0 ? NotFound() : RedirectToAction(nameof(Index));
    }
}
