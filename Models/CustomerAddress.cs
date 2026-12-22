
using System.ComponentModel.DataAnnotations;

namespace WellBeingPharmacy.Models
{
    public class CustomerAddress
    {
        public int Id { get; set; }

        public int CustomerProfileId { get; set; }

        public CustomerProfile? CustomerProfile { get; set; }

        [Required]
        [StringLength(100)]
        public string AddressTitle { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        public string FullAddress { get; set; } = string.Empty;

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(20)]
        public string? PostalCode { get; set; }

        public bool IsDefault { get; set; }
    }
}
