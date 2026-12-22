
using System.ComponentModel.DataAnnotations;

namespace WellBeingPharmacy.Models
{
    public class Order
    {
        public int Id { get; set; }

        // Customer Information
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string DeliveryAddress { get; set; } = string.Empty;

        // Order Information
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Range(0.01, 10000000)]
        public decimal TotalAmount { get; set; }

        // Payment Information
        [Required]
        public string PaymentMethod { get; set; } = "Cash on Delivery";

        [Required]
        public string PaymentStatus { get; set; } = "Pending";

        // Order Status
        [Required]
        public string OrderStatus { get; set; } = "Pending";

        // Products included in this order
        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}
