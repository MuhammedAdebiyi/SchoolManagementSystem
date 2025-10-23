using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AlAwwalSchoolPortal.Models;
using AlAwwalSchoolPortal.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AlAwwalSchoolPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        public AdminController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // ==============================
        // 🧭 DASHBOARD
        // ==============================
        [HttpGet]
        public IActionResult Index()
        {
            var totalStudents = _context.Students.Count();
            var totalTeachers = _userManager.GetUsersInRoleAsync("Teacher").Result.Count;

            // Safely calculate total fees (if Fees table exists)
            var totalFees = _context.Fees.Any()
                ? _context.Fees.Sum(f => f.AmountPaid)
                : 0;

            // Calculate today's attendance (if Attendance table exists)
            var todayAttendance = _context.AttendanceRecords
                .Count(a => a.Date == DateTime.Today && a.IsPresent);

            var totalExpectedAttendance = _context.Students.Count();
            double attendanceRate = totalExpectedAttendance == 0
                ? 0
                : (double)todayAttendance / totalExpectedAttendance;

            var dashboard = new DashboardViewModel
            {
                TotalStudents = totalStudents,
                TotalTeachers = totalTeachers,
                TotalFeesCollected = totalFees,
                AttendanceToday = attendanceRate
            };

            return View(dashboard);
        }

        // ==============================
        // 🧑‍🏫 REGISTER TEACHER
        // ==============================
        [HttpGet]
        public IActionResult RegisterTeacher()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterTeacher(RegisterTeacherViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (string.IsNullOrEmpty(model.TempPassword))
                model.TempPassword = "Temp@" + new Random().Next(1000, 9999);

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.WhatsAppNumber
            };

            var result = await _userManager.CreateAsync(user, model.TempPassword);

            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync("Teacher"))
                    await _roleManager.CreateAsync(new IdentityRole("Teacher"));

                await _userManager.AddToRoleAsync(user, "Teacher");

                TempData["Message"] = $"Teacher registered successfully! Temporary Password: {model.TempPassword}";

                // TODO: send WhatsApp message here
                return RedirectToAction("RegisterTeacher");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // ==============================
        // 📋 VIEW STUDENTS
        // ==============================
        public IActionResult ViewStudents()
        {
            var students = _context.Students.ToList();
            return View(students);
        }

        // ==============================
        // ✅ APPROVE ADMISSION
        // ==============================
        [HttpPost]
        public IActionResult ApproveAdmission(int id)
        {
            var admission = _context.Admissions.FirstOrDefault(a => a.Id == id);
            if (admission != null)
            {
                admission.IsApproved = true;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
