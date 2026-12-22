
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WellBeingPharmacy.Data;
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const string CartSessionKey = "ShoppingCart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get cart items from Session
        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson)
                   ?? new List<CartItem>();
        }

        // Save cart items in Session
        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);

            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }

        // Display shopping cart
        public IActionResult Index()
        {
            var cart = GetCart();

            ViewBag.GrandTotal = cart.Sum(item => item.Total);

            return View(cart);
        }

        // Add product to cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            if (quantity < 1)
            {
                TempData["CartMessage"] = "Please select a valid quantity.";
                return RedirectToAction("Index", "Shop");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

            if (product.StockQuantity <= 0)
            {
                TempData["CartMessage"] = "This product is out of stock.";
                return RedirectToAction("Details", "Shop",
                    new { id = productId });
            }

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(
                item => item.ProductId == productId);

            int currentQuantity = existingItem?.Quantity ?? 0;

            if (currentQuantity + quantity > product.StockQuantity)
            {
                TempData["CartMessage"] =
                    $"Only {product.StockQuantity} units are available.";

                return RedirectToAction("Details", "Shop",
                    new { id = productId });
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Quantity = quantity
                });
            }

            SaveCart(cart);

            TempData["CartMessage"] =
                $"{product.Name} added to your cart successfully.";

            return RedirectToAction("Index", "Shop");
        }

        // Update product quantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int productId, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(
                i => i.ProductId == productId);

            if (item == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (quantity <= 0)
            {
                cart.Remove(item);
                SaveCart(cart);

                TempData["CartMessage"] = "Product removed from your cart.";

                return RedirectToAction(nameof(Index));
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                cart.Remove(item);
                SaveCart(cart);

                TempData["CartMessage"] = "Product is no longer available.";

                return RedirectToAction(nameof(Index));
            }

            if (quantity > product.StockQuantity)
            {
                TempData["CartMessage"] =
                    $"Only {product.StockQuantity} units are available.";

                return RedirectToAction(nameof(Index));
            }

            item.Quantity = quantity;

            // Refresh price and image from the database
            item.Price = product.Price;
            item.ProductName = product.Name;
            item.ImageUrl = product.ImageUrl;

            SaveCart(cart);

            TempData["CartMessage"] = "Cart updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Remove a product from cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(
                i => i.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }

            TempData["CartMessage"] = "Product removed from your cart.";

            return RedirectToAction(nameof(Index));
        }

        // Empty the entire cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartSessionKey);

            TempData["CartMessage"] = "Your cart has been cleared.";

            return RedirectToAction(nameof(Index));
        }
    }
}
