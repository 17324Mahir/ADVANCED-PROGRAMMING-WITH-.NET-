using Microsoft.AspNetCore.Mvc;

namespace Firsttry.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
