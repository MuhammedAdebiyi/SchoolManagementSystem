using Microsoft.AspNetCore.Mvc;

namespace AlAwwalSchoolPortal.Controllers
{
    public class ManagementController : Controller
    {
        public IActionResult Index()
        {
            return Content("Welcome to Management Dashboard (placeholder)");
        }
    }
}
