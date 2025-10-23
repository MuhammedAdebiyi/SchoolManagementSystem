using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using AlAwwalSchoolPortal.Data;
using AlAwwalSchoolPortal.Models;

namespace AlAwwalSchoolPortal.Controllers
{
    public class AdmissionsController : Controller
    {
        private readonly AppDbContext _context;

        public AdmissionsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Admissions/Apply
        [HttpGet]
        public IActionResult Apply()
        {
            var model = new ApplyAdmissionViewModel
            {
                Years = Enumerable.Range(1, 12)
                    .Select(y => new SelectListItem
                    {
                        Value = y.ToString(),
                        Text = "Year " + y
                    }).ToList()
            };

            return View(model);
        }

        // POST: /Admissions/Apply
        [HttpPost]
        public IActionResult Apply(ApplyAdmissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Repopulate dropdown if validation fails
                model.Years = Enumerable.Range(1, 12)
                    .Select(y => new SelectListItem
                    {
                        Value = y.ToString(),
                        Text = "Year " + y
                    }).ToList();

                return View(model);
            }

            // Save student to database
            var student = new Student
            {
                FirstName = model.FirstName,
                MiddleName = model.MiddleName,
                LastName = model.LastName,
                GuardianName = model.GuardianName,
                GuardianWhatsapp = model.GuardianWhatsapp,
                Address = model.Address,
                Year = model.Year,
                Status = "Pending",
                AppliedOn = DateTime.UtcNow
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            TempData["Message"] = "Application submitted successfully!";
            return RedirectToAction("Apply");
        }
    }
}
