
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.ViewModels
{
    public class SalesReportViewModel
    {
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal TotalRevenue { get; set; }

        public int TotalOrders { get; set; }

        public decimal AverageOrderValue { get; set; }

        public List<Order> Orders { get; set; }
            = new List<Order>();
    }
}
