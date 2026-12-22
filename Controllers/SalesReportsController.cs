
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Data;
using WellBeingPharmacy.ViewModels;

namespace WellBeingPharmacy.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SalesReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesReportsController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            DateTime? startDate,
            DateTime? endDate)
        {
            // Default report period: current month
            DateTime start = startDate?.Date
                ?? new DateTime(DateTime.Today.Year,
                                DateTime.Today.Month, 1);

            DateTime end = endDate?.Date
                ?? DateTime.Today;

            if (end < start)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "End date cannot be earlier than start date.");

                end = start;
            }

            // Get orders within the selected date range
            var orders = await _context.Orders
                .Where(o =>
                    o.OrderDate >= start &&
                    o.OrderDate < end.AddDays(1) &&
                    o.OrderStatus != "Cancelled" &&
                    o.PaymentStatus != "Refunded")
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            // Calculate report statistics
            decimal totalRevenue = orders.Sum(o => o.TotalAmount);

            int totalOrders = orders.Count;

            decimal averageOrderValue = totalOrders > 0
                ? totalRevenue / totalOrders
                : 0;

            // Prepare report data
            var report = new SalesReportViewModel
            {
                StartDate = start,
                EndDate = end,
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                AverageOrderValue = averageOrderValue,
                Orders = orders
            };

            return View(report);
        }
    }
}
