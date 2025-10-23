using Microsoft.AspNetCore.Mvc;
using AlAwwalSchoolPortal.Data;
using AlAwwalSchoolPortal.Models;

namespace AlAwwalSchoolPortal.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Student/Apply
        [HttpGet]
        public IActionResult Apply()
        {
            // Prepare year dropdown 1-12
            ViewBag.Years = Enumerable.Range(1, 12).ToList();
            return View();
        }

        // POST: Student/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(Student model)
        {
            if (!ModelState.IsValid)
            {
                // Re-populate the year dropdown if validation fails
                ViewBag.Years = Enumerable.Range(1, 12).ToList();
                return View(model);
            }

            // Set default status
            model.Status = "Pending";
            model.AppliedOn = DateTime.UtcNow;

            // Save to database
            _context.Students.Add(model);
            _context.SaveChanges();

            ViewBag.Message = "Application submitted successfully!";
            ModelState.Clear();

            // Re-populate year dropdown
            ViewBag.Years = Enumerable.Range(1, 12).ToList();
            return View();
        }
    }
}
