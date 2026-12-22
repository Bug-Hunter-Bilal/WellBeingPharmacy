
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WellBeingPharmacy.Data;
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        private const string CartSessionKey = "ShoppingCart";

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Display Checkout Page
        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                TempData["CartMessage"] = "Your cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.GrandTotal = cart.Sum(item => item.Total);

            return View();
        }

        // Place Order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(
            string customerName,
            string phoneNumber,
            string deliveryAddress)
        {
            // Validate Customer Information
            if (string.IsNullOrWhiteSpace(customerName) ||
                string.IsNullOrWhiteSpace(phoneNumber) ||
                string.IsNullOrWhiteSpace(deliveryAddress))
            {
                TempData["CheckoutError"] =
                    "Please fill in all delivery information.";

                return RedirectToAction(nameof(Index));
            }

            var cart = GetCart();

            if (!cart.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            // Get Logged-in Customer
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            // Start Database Transaction
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                decimal grandTotal = 0;

                var orderItems = new List<OrderItem>();

                // Verify Current Products and Stock
                foreach (var cartItem in cart)
                {
                    var product = await _context.Products
                        .FirstOrDefaultAsync(
                            p => p.Id == cartItem.ProductId);

                    if (product == null)
                    {
                        throw new InvalidOperationException(
                            "A product in your cart is no longer available.");
                    }

                    if (cartItem.Quantity <= 0 ||
                        product.StockQuantity < cartItem.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for {product.Name}.");
                    }

                    // Use the current database price
                    grandTotal += product.Price * cartItem.Quantity;

                    orderItems.Add(new OrderItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = cartItem.Quantity
                    });

                    // Reduce Inventory
                    product.StockQuantity -= cartItem.Quantity;
                }

                // Create Order
                var order = new Order
                {
                    UserId = userId,
                    CustomerName = customerName.Trim(),
                    PhoneNumber = phoneNumber.Trim(),
                    DeliveryAddress = deliveryAddress.Trim(),
                    OrderDate = DateTime.Now,
                    TotalAmount = grandTotal,
                    PaymentMethod = "Cash on Delivery",
                    PaymentStatus = "Pending",
                    OrderStatus = "Pending",
                    OrderItems = orderItems
                };

                // Save Order and Order Items
                _context.Orders.Add(order);

                await _context.SaveChangesAsync();

                // Commit Transaction
                await transaction.CommitAsync();

                // Clear Cart After Successful Order
                HttpContext.Session.Remove(CartSessionKey);

                TempData["OrderSuccess"] =
                    $"Your order #{order.Id} has been placed successfully.";

                return RedirectToAction(
                    nameof(Confirmation),
                    new { id = order.Id });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                TempData["CheckoutError"] =
                    ex is InvalidOperationException
                        ? ex.Message
                        : "Unable to place your order. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }

        // Display Order Confirmation
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            var userId = _userManager.GetUserId(User);

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o =>
                    o.Id == id && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Read Cart from Session
        private List<CartItem> GetCart()
        {
            var cartJson =
                HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            return JsonSerializer.Deserialize<List<CartItem>>(
                cartJson) ?? new List<CartItem>();
        }
    }
}
