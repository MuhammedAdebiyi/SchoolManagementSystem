using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AlAwwalSchoolPortal.Models;

namespace AlAwwalSchoolPortal.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        // GET: /Account/Login
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            // If the user is already logged in, redirect based on role
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return await RedirectToRoleDashboard();
            }

            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
                if (result.Succeeded)
                {
                    return await RedirectToRoleDashboard(user);
                }
            }

            ViewBag.ErrorMessage = "Invalid login attempt!";
            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        // Helper: Redirect user based on role
        private async Task<IActionResult> RedirectToRoleDashboard(IdentityUser? user = null)
        {
            if (user == null)
            {
                user = await _userManager.GetUserAsync(User);
            }

            if (user != null)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Index", "Admin");
                if (await _userManager.IsInRoleAsync(user, "Teacher"))
                    return RedirectToAction("Index", "Teacher");
                if (await _userManager.IsInRoleAsync(user, "Management"))
                    return RedirectToAction("Index", "Management");
            }

            // Default fallback
            return RedirectToAction("Login", "Account");
        }
    }
}
