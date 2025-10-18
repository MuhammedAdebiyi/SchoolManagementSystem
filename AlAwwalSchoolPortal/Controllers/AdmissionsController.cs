using Microsoft.AspNetCore.Mvc;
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

        [HttpGet]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();

                // Send WhatsApp confirmation in background
                _ = SendWhatsAppConfirmationAsync(student);

                TempData["Message"] = "Application submitted successfully! A confirmation message has been sent to your WhatsApp.";
                return RedirectToAction("Apply"); // clears the form
            }

            return View(student);
        }

        public IActionResult List()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        // 🟢 Placeholder method – we'll implement this next
        private async Task SendWhatsAppConfirmationAsync(Student student)
        {
            try
            {
                // TODO: Use WhatsApp Cloud API (we’ll implement next)
                // For now, just simulate async call
                await Task.Delay(200);
                Console.WriteLine($"WhatsApp confirmation prepared for {student.GuardianName} ({student.GuardianWhatsapp})");
            }
            catch (Exception ex)
            {
                // Log error but don’t crash the main flow
                Console.WriteLine($"Error sending WhatsApp message: {ex.Message}");
            }
        }
    }
}
