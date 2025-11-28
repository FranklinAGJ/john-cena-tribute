using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CenaTribute.Data;
using CenaTribute.Models;

namespace CenaTribute.Controllers
{
    public class AdminController : Controller
    {
        private readonly WweDbContext _context;

        public AdminController(WweDbContext context)
        {
            _context = context;
        }

        // Check if user is logged in as admin
        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }

        // Redirect to login if not authenticated
        private IActionResult RequireLogin()
        {
            TempData["Error"] = "Please login to access the admin panel.";
            return RedirectToAction("Login", "Auth");
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            UpdateCartCount();
            ViewBag.ProductCount = await _context.Products.CountAsync();
            ViewBag.FeedbackCount = await _context.Feedbacks.CountAsync();
            ViewBag.MessageCount = await _context.CenaFanMessages.CountAsync();
            ViewBag.AdminUser = HttpContext.Session.GetString("AdminUser");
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

        // Products Management
        public async Task<IActionResult> Products()
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        public IActionResult CreateProduct()
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product created successfully!";
                return RedirectToAction("Products");
            }
            return View(product);
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(int id, Product product)
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            if (id != product.ProductId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product updated successfully!";
                return RedirectToAction("Products");
            }
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product deleted successfully!";
            }
            return RedirectToAction("Products");
        }

        // Feedback Management
        public async Task<IActionResult> Feedbacks()
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            var feedbacks = await _context.Feedbacks.OrderByDescending(f => f.Date).ToListAsync();
            return View(feedbacks);
        }

        // Fan Messages Management
        public async Task<IActionResult> FanMessages()
        {
            if (!IsAdminLoggedIn())
            {
                return RequireLogin();
            }

            var messages = await _context.CenaFanMessages.OrderByDescending(m => m.Date).ToListAsync();
            return View(messages);
        }
    }
}

