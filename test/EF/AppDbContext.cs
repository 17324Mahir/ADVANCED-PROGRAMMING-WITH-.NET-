using Microsoft.EntityFrameworkCore;
using MyFirstWebAPI.Models;

namespace MyFirstWebAPI.EF;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>().HasData(new Student
        {
            Id = new Guid("196069a1-37cd-4bb1-84c2-bdcb97e315d3"),
            Name = "Mr Rahman 101",
            Department = "CSE",
            Email = "rahman1@aiub.edu",
            // A fixed ASP.NET Core Identity hash keeps the migration seed deterministic.
            PasswordHash = "AQAAAAIAAYagAAAAENeCLnpTHYG+R00h4DEja1wKNtsLT1M5EwY8hT7NvWbZcyAqVxkKb4aMA+aOvgmq7Q=="
        });
    }
}
