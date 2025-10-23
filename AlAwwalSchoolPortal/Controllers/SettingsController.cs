using Microsoft.AspNetCore.Mvc;
using AlAwwalSchoolPortal.Models;
using AlAwwalSchoolPortal.Data;
using System.Linq;

namespace AlAwwalSchoolPortal.Controllers
{
    public class SettingsController : Controller
    {
        private readonly AppDbContext _context; 

        public SettingsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var setting = _context.SchoolSettings.FirstOrDefault();
            return View(setting ?? new SchoolSetting());
        }

        [HttpPost]
        public IActionResult Save(SchoolSetting model)
        {
            var existing = _context.SchoolSettings.FirstOrDefault();

            if (existing == null)
                _context.SchoolSettings.Add(model);
            else
            {
                existing.Session = model.Session;
                existing.Term = model.Term;
                existing.AcademicYear = model.AcademicYear;
            }

            _context.SaveChanges();
            TempData["Success"] = "School settings updated successfully.";
            return RedirectToAction("Index");
        }
    }
}
