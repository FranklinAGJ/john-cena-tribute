using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CenaTribute.Models;
using CenaTribute.Data;

namespace CenaTribute.Controllers
{
    public class ProductsController : Controller
    {
        private readonly WweDbContext _context;

        public ProductsController(WweDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            UpdateCartCount();
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            UpdateCartCount();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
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
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            try
            {
                // Validate quantity
                if (quantity < 1 || quantity > 10)
                {
                    TempData["Error"] = "Quantity must be between 1 and 10";
                    return RedirectToAction("Details", new { id = productId });
                }

                // Check if product exists
                var product = _context.Products.Find(productId);
                if (product == null)
                {
                    TempData["Error"] = "Product not found";
                    return RedirectToAction("Index");
                }

                // For demo purposes, we'll use session to store cart
                // In production, you'd use proper user authentication
                var cart = HttpContext.Session.GetString("Cart") ?? "";
                var cartItems = cart.Split(',')
                    .Where(x => !string.IsNullOrEmpty(x) && x.Contains(':'))
                    .Where(x => !x.StartsWith($"{productId}:"))
                    .ToList();
                
                cartItems.Add($"{productId}:{quantity}");
                
                HttpContext.Session.SetString("Cart", string.Join(",", cartItems));
                
                TempData["Success"] = $"{product.Name} added to cart!";
            }
            catch (Exception)
            {
                TempData["Error"] = "Error adding product to cart";
            }
            
            return RedirectToAction("Details", new { id = productId });
        }
    }
}
