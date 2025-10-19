using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AlAwwalSchoolPortal.Models;

namespace AlAwwalSchoolPortal.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Dashboard (Admin only)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // GET: Register Teacher (Admin only)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult RegisterTeacher()
        {
            return View();
        }

        // POST: Register Teacher (Admin only)
        [Authorize(Roles = "Admin")]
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

                // TODO: Send WhatsApp message

                return RedirectToAction("RegisterTeacher");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }
    }
}
