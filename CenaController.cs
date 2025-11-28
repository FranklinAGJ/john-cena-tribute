using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CenaTribute.Data;
using CenaTribute.Models;

namespace CenaTribute.Controllers
{
    public class CenaController : Controller
    {
        private readonly WweDbContext _context;

        public CenaController(WweDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            UpdateCartCount();
            // Random quote generator
            var quotes = new[]
            {
                "Never Give Up!",
                "Hustle, Loyalty, Respect!",
                "The only way to do great work is to love what you do.",
                "Champions aren't made in gyms. Champions are made from something deep inside them.",
                "You can't see me, but I can see you!",
                "Rise above hate!",
                "The time is now!"
            };
            ViewBag.Quote = quotes[new Random().Next(quotes.Length)];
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
        public async Task<IActionResult> SubmitMessage(CenaFanMessage fanMessage)
        {
            if (ModelState.IsValid)
            {
                fanMessage.Date = DateTime.Now;
                _context.CenaFanMessages.Add(fanMessage);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thank you for your message! John Cena appreciates your support!";
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }
    }
}
