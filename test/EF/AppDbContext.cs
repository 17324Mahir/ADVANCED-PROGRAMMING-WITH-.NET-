using Microsoft.EntityFrameworkCore;
using MyFirstWebAPI.Model;

namespace MyFirstWebAPI.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(new Student
            {
                id = new Guid("196069a1-37cd-4bb1-84c2-bdcb97e315d3"),
                name = "Mr Rahman 101",
                department = "CSE",
                email = "rahman1@aiub.edu",
                // A fixed ASP.NET Core Identity hash keeps the migration seed deterministic.
                passwordHash = "AQAAAAIAAYagAAAAENeCLnpTHYG+R00h4DEja1wKNtsLT1M5EwY8hT7NvWbZcyAqVxkKb4aMA+aOvgmq7Q=="
            });
        }
    }
}
