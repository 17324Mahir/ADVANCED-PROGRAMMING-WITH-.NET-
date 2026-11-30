using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstWebAPI.EF;

namespace MyFirstWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DatabaseController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Check()
        {
            var database = _context.Database.SqlQuery<string>($"SELECT DB_NAME() AS [Value]").Single();
            return Ok(new { status = "connected", database });
        }
    }
}
