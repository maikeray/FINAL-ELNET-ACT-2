using Activity_2.Models;
using Activity_2.Services;
using Microsoft.AspNetCore.Mvc;

namespace Activity_2.Controllers
{
    public class DashboardController : Controller
    {
        // GET: /Dashboard/Index
        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            var email = HttpContext.Session.GetString("UserEmail") ?? "";
            var name = HttpContext.Session.GetString("UserName") ?? "Guest";

            var vm = new DashboardViewModel
            {
                Role = role,
                UserName = name,
                TotalUsers = DataStore.Users.Count,
                TotalTransactions = DataStore.Transactions.Count,
                TotalCredits = DataStore.Transactions
                    .Where(t => t.Type == "Credit").Sum(t => t.Amount),
                TotalDebits = DataStore.Transactions
                    .Where(t => t.Type == "Debit").Sum(t => t.Amount),
            };

            if (role == "Admin")
            {
                vm.RecentTransactions = DataStore.Transactions
                    .OrderByDescending(t => t.Date).ToList();
                vm.AllUsers = DataStore.Users.ToList();
            }
            else
            {
                vm.RecentTransactions = DataStore.Transactions
                    .Where(t => t.CreatedBy == email)
                    .OrderByDescending(t => t.Date).ToList();
            }

            return View(vm);
        }

        // POST: /Dashboard/SwitchRole
        [HttpPost]
        public IActionResult SwitchRole(string role)
        {
            // Only allow switching to Admin if the user is actually an Admin
            var email = HttpContext.Session.GetString("UserEmail") ?? "";
            var user = DataStore.Users.FirstOrDefault(u => u.Email == email);

            if (user != null && user.Role == "Admin")
            {
                HttpContext.Session.SetString("UserRole", role);
            }
            else
            {
                // Force Guest if not an actual Admin
                HttpContext.Session.SetString("UserRole", "Guest");
            }

            return RedirectToAction("Index");
        }
    }
}