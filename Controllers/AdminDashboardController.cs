
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Data;
using WellBeingPharmacy.ViewModels;

namespace WellBeingPharmacy.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminDashboardController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = new AdminDashboardViewModel();

            // Total Revenue (excluding cancelled and refunded orders)
            dashboard.TotalRevenue = await _context.Orders
                .Where(o =>
                    o.OrderStatus != "Cancelled" &&
                    o.PaymentStatus != "Refunded")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            // Order Statistics
            dashboard.TotalOrders = await _context.Orders.CountAsync();

            dashboard.PendingOrders = await _context.Orders
                .CountAsync(o => o.OrderStatus == "Pending");

            dashboard.DeliveredOrders = await _context.Orders
                .CountAsync(o => o.OrderStatus == "Delivered");

            // Product Statistics
            dashboard.TotalProducts = await _context.Products
                .CountAsync();

            dashboard.LowStockProducts = await _context.Products
                .CountAsync(p =>
                    p.StockQuantity > 0 &&
                    p.StockQuantity <= 5);

            // Customer Statistics
            var customers = await _userManager
                .GetUsersInRoleAsync("Customer");

            dashboard.TotalCustomers = customers.Count;

            // Recent Orders
            dashboard.RecentOrders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View(dashboard);
        }
    }
}
