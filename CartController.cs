using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CenaTribute.Data;
using CenaTribute.Models;

namespace CenaTribute.Controllers
{
    public class CartController : Controller
    {
        private readonly WweDbContext _context;

        public CartController(WweDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            UpdateCartCount();
            var cart = HttpContext.Session.GetString("Cart") ?? "";
            if (string.IsNullOrEmpty(cart))
            {
                ViewBag.Total = 0;
                return View(new List<CartViewModel>());
            }

            var cartItems = cart.Split(',')
                .Where(x => !string.IsNullOrEmpty(x) && x.Contains(':'))
                .Select(x =>
                {
                    var parts = x.Split(':');
                    if (parts.Length == 2 && int.TryParse(parts[0], out int productId) && int.TryParse(parts[1], out int quantity) && quantity > 0)
                    {
                        return new { ProductId = productId, Quantity = quantity };
                    }
                    return null;
                })
                .Where(x => x != null)
                .ToList();

            if (cartItems.Count == 0)
            {
                ViewBag.Total = 0;
                return View(new List<CartViewModel>());
            }

            var productIds = cartItems.Select(x => x.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync();

            if (products.Count == 0)
            {
                ViewBag.Total = 0;
                return View(new List<CartViewModel>());
            }

            var cartView = new List<CartViewModel>();
            foreach (var product in products)
            {
                var item = cartItems.FirstOrDefault(c => c != null && c.ProductId == product.ProductId);
                if (item != null && product != null)
                {
                    var quantity = item.Quantity > 0 ? item.Quantity : 1;
                    cartView.Add(new CartViewModel
                    {
                        Product = product,
                        Quantity = quantity,
                        Total = product.Price * quantity
                    });
                }
            }

            ViewBag.Total = cartView.Sum(x => x.Total);
            return View(cartView);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            try
            {
                var cart = HttpContext.Session.GetString("Cart") ?? "";
                if (string.IsNullOrEmpty(cart))
                {
                    return RedirectToAction("Index");
                }

                var cartItems = cart.Split(',')
                    .Where(x => !string.IsNullOrEmpty(x) && x.Contains(':'))
                    .Where(x => !x.StartsWith($"{productId}:"))
                    .ToList();
                
                HttpContext.Session.SetString("Cart", string.Join(",", cartItems));
                TempData["Success"] = "Item removed from cart";
            }
            catch (Exception)
            {
                TempData["Error"] = "Error removing item from cart";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            try
            {
                var cart = HttpContext.Session.GetString("Cart") ?? "";
                var cartItems = cart.Split(',')
                    .Where(x => !string.IsNullOrEmpty(x) && x.Contains(':'))
                    .Where(x => !x.StartsWith($"{productId}:"))
                    .ToList();
                
                if (quantity > 0 && quantity <= 10)
                {
                    cartItems.Add($"{productId}:{quantity}");
                }
                
                HttpContext.Session.SetString("Cart", string.Join(",", cartItems));
                TempData["Success"] = "Cart updated";
            }
            catch (Exception)
            {
                TempData["Error"] = "Error updating cart";
            }
            return RedirectToAction("Index");
        }

        public IActionResult Checkout()
        {
            UpdateCartCount();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Clear cart after checkout
                HttpContext.Session.Remove("Cart");
                TempData["Success"] = "Thank you for your order! (This is a demo - no actual payment was processed)";
                return RedirectToAction("Index", "Home");
            }
            return View(model);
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

