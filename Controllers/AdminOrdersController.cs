
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Data;
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminOrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminOrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all customer orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // Display details of a selected order
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // Update order and payment statuses
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            string orderStatus,
            string paymentStatus)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            string[] validOrderStatuses =
            {
                "Pending",
                "Processing",
                "Shipped",
                "Delivered",
                "Cancelled"
            };

            string[] validPaymentStatuses =
            {
                "Pending",
                "Paid",
                "Failed",
                "Refunded"
            };

            if (!validOrderStatuses.Contains(orderStatus) ||
                !validPaymentStatuses.Contains(paymentStatus))
            {
                TempData["OrderMessage"] =
                    "Invalid order or payment status.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }

            // Prevent marking a cancelled order as delivered
            if (orderStatus == "Delivered" &&
                order.OrderStatus == "Cancelled")
            {
                TempData["OrderMessage"] =
                    "A cancelled order cannot be marked as delivered.";

                return RedirectToAction(
                    nameof(Details),
                    new { id });
            }

            order.OrderStatus = orderStatus;
            order.PaymentStatus = paymentStatus;

            await _context.SaveChangesAsync();

            TempData["OrderMessage"] =
                "Order status updated successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id });
        }
    }
}
