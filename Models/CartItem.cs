
namespace WellBeingPharmacy.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public int Quantity { get; set; }

        // Calculate the total price for this cart item
        public decimal Total
        {
            get
            {
                return Price * Quantity;
            }
        }
    }
}
