using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CenaTribute.Data;

namespace CenaTribute.Controllers
{
    public class HomeController : Controller
    {
        private readonly WweDbContext _context;

        public HomeController(WweDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get latest products for featured section
            var featuredProducts = await _context.Products.Take(3).ToListAsync();
            ViewBag.FeaturedProducts = featuredProducts;
            
            // Update cart count
            UpdateCartCount();
            
            return View();
        }

        public IActionResult About()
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
    }
}
