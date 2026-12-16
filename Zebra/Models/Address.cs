using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class Address
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Company { get; set; }

        [Required]
        [StringLength(255)]
        public string AddressLine { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Apartment { get; set; }

        [Required]
        [StringLength(255)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string PostalCode { get; set; } = string.Empty;
    }
}