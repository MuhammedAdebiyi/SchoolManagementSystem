using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AlAwwalSchoolPortal.Models;

namespace AlAwwalSchoolPortal.Controllers
{
    public class StudentController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public StudentController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        // GET: Student/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Student/Login
        [HttpPost]
        public async Task<IActionResult> Login(StudentLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Find student by WhatsApp number (stored in PhoneNumber)
            var student = _userManager.Users.FirstOrDefault(u => u.PhoneNumber == model.WhatsAppNumber);

            if (student != null)
            {
                var result = await _signInManager.PasswordSignInAsync(student, model.Password, model.RememberMe, false);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "StudentDashboard"); // placeholder dashboard
                }
            }

            ViewBag.ErrorMessage = "Invalid WhatsApp number or password";
            return View(model);
        }

        // POST: Student/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
