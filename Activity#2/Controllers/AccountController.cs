using Activity_2.Models;
using Activity_2.Services;
using Microsoft.AspNetCore.Mvc;

namespace Activity_2.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Register
        public IActionResult Register() => View();

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(UserRegistration model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (DataStore.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(model);
            }

            model.Id = DataStore.UserIdCounter++;
            var currentRole = HttpContext.Session.GetString("UserRole") ?? "";
            model.Role = currentRole == "Admin" ? "Admin" : "Guest";
            model.RegisteredAt = DateTime.Now;
            DataStore.Users.Add(model);

            TempData["Success"] = $"Registration successful! Welcome, {model.Name}.";
            return RedirectToAction("Login");
        }

        // GET: /Account/Login
        public IActionResult Login() => View();

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var user = DataStore.Users.FirstOrDefault(u =>
                u.Email == email && u.Password == password);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View();
            }

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserRole", user.Role);

            return RedirectToAction("Index", "Dashboard");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}