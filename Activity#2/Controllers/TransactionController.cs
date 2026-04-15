using Activity_2.Models;
using Activity_2.Services;
using Microsoft.AspNetCore.Mvc;

namespace Activity_2.Controllers
{
    public class TransactionController : Controller
    {
        // GET: /Transaction/Index
        public IActionResult Index(string? search, string? filterType, string? filterCategory)
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            var email = HttpContext.Session.GetString("UserEmail") ?? "";

            var transactions = role == "Admin"
                ? DataStore.Transactions.AsQueryable()
                : DataStore.Transactions.Where(t => t.CreatedBy == email).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                transactions = transactions.Where(t =>
                    t.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    t.Category.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(filterType))
                transactions = transactions.Where(t => t.Type == filterType);

            if (!string.IsNullOrEmpty(filterCategory))
                transactions = transactions.Where(t => t.Category == filterCategory);

            ViewBag.Role = role;
            ViewBag.Search = search;
            ViewBag.FilterType = filterType;
            ViewBag.FilterCategory = filterCategory;
            ViewBag.Categories = DataStore.Transactions
                .Select(t => t.Category).Distinct().ToList();

            return View(transactions.OrderByDescending(t => t.Date).ToList());
        }

        // GET: /Transaction/Create
        public IActionResult Create()
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            if (role != "Admin")
                return RedirectToAction("Index");

            return View();
        }

        // POST: /Transaction/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Transaction model)
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            if (role != "Admin")
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            model.Id = DataStore.TransactionIdCounter++;
            model.Date = DateTime.Now;
            model.CreatedBy = HttpContext.Session.GetString("UserEmail") ?? "";
            DataStore.Transactions.Add(model);

            TempData["Success"] = "Transaction added successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Transaction/Edit/5
        public IActionResult Edit(int id)
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            if (role != "Admin")
                return RedirectToAction("Index");

            var tx = DataStore.Transactions.FirstOrDefault(t => t.Id == id);
            if (tx == null)
                return NotFound();

            return View(tx);
        }

        // POST: /Transaction/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Transaction model)
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            if (role != "Admin")
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            var tx = DataStore.Transactions.FirstOrDefault(t => t.Id == id);
            if (tx == null)
                return NotFound();

            tx.Description = model.Description;
            tx.Amount = model.Amount;
            tx.Type = model.Type;
            tx.Category = model.Category;

            TempData["Success"] = "Transaction updated successfully!";
            return RedirectToAction("Index");
        }

        // GET: /Transaction/Delete/5
        public IActionResult Delete(int id)
        {
            var role = HttpContext.Session.GetString("UserRole") ?? "Guest";
            if (role != "Admin")
                return RedirectToAction("Index");

            var tx = DataStore.Transactions.FirstOrDefault(t => t.Id == id);
            if (tx == null)
                return NotFound();

            DataStore.Transactions.Remove(tx);
            TempData["Success"] = "Transaction deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}