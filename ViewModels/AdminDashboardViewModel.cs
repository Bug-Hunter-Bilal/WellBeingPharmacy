
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.ViewModels
{
    public class AdminDashboardViewModel
    {
        // Sales Information
        public decimal TotalRevenue { get; set; }

        // Order Statistics
        public int TotalOrders { get; set; }

        public int PendingOrders { get; set; }

        public int DeliveredOrders { get; set; }

        // Product Statistics
        public int TotalProducts { get; set; }

        public int LowStockProducts { get; set; }

        // Customer Statistics
        public int TotalCustomers { get; set; }

        // Recent Orders
        public List<Order> RecentOrders { get; set; }
            = new List<Order>();
    }
}
