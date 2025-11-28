using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CenaTribute.Data;
using CenaTribute.Models;

namespace CenaTribute.Controllers
{
    public class ContactController : Controller
    {
        private readonly WweDbContext _context;

        public ContactController(WweDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            UpdateCartCount();
            return View();
        }

        private void UpdateCartCount()
        {
            var cart = HttpContext.Session.GetString("Cart") ?? "";
            var count = 0;
            if (!string.IsNullOrEmpty(cart))
            {
                count = cart.Split(',').Where(x => !string.IsNullOrEmpty(x) && x.Contains(':')).Count();
            }
            ViewBag.CartCount = count;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                feedback.Date = DateTime.Now;
                _context.Feedbacks.Add(feedback);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thank you for your feedback! We'll get back to you soon.";
                return RedirectToAction("Index");
            }
            return View(feedback);
        }
    }
}

