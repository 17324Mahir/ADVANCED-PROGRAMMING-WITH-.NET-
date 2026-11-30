using System.Linq.Expressions;

namespace MyFirstWebAPI.Models;

public sealed record StudentListItem(Guid Id, string Name, string? Department, string Email)
{
    public static Expression<Func<Student, StudentListItem>> Projection { get; } =
        student => new StudentListItem(student.Id, student.Name, student.Department, student.Email);
}
