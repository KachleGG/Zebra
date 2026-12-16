using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class ShippingMethod
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}