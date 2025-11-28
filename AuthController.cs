using Microsoft.AspNetCore.Mvc;

namespace CenaTribute.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            // If already logged in, redirect to admin
            if (IsLoggedIn())
            {
                return RedirectToAction("Index", "Admin");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            // Simple authentication - username: john, password: frank
            if (username == "john" && password == "frank")
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                HttpContext.Session.SetString("AdminUser", username);
                TempData["Success"] = "Login successful! Welcome, Admin.";
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                TempData["Error"] = "Invalid username or password";
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            HttpContext.Session.Remove("AdminUser");
            TempData["Success"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Home");
        }

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }
    }
}

