using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class PaymentType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}