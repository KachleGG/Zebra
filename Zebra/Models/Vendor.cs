using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class Vendor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}