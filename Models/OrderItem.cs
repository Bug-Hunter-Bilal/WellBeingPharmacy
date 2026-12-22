
using System.ComponentModel.DataAnnotations;

namespace WellBeingPharmacy.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        // Relationship with Order
        public int OrderId { get; set; }

        public Order? Order { get; set; }

        // Product Information
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        // Calculate total for this product
        public decimal Total
        {
            get
            {
                return Price * Quantity;
            }
        }
    }
}
