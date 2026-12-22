
using System.ComponentModel.DataAnnotations;

namespace WellBeingPharmacy.Models
{
    public class CustomerProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        public ICollection<CustomerAddress> Addresses { get; set; }
            = new List<CustomerAddress>();
    }
}
