using Microsoft.AspNetCore.Mvc;

namespace AlAwwalSchoolPortal.Controllers
{
    public class TeacherController : Controller
    {
        public IActionResult Index()
        {
            return Content("Welcome to Teacher Dashboard (placeholder)");
        }
    }
}


