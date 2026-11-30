using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstWebAPI.EF;

namespace MyFirstWebAPI.Controllers;

[ApiController]
public class DatabaseController(AppDbContext context) : ControllerBase
{
    [HttpGet("/api/database")]
    public async Task<IActionResult> Check(CancellationToken cancellationToken)
    {
        var database = await context.Database.SqlQuery<string>($"SELECT DB_NAME() AS [Value]")
            .SingleAsync(cancellationToken);
        return Ok(new { status = "connected", database });
    }
}
