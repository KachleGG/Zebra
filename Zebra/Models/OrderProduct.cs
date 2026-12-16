using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class OrderProduct
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int? ProductId { get; set; }

        [Required]
        [StringLength(255)]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Size { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal DiscountPercent { get; set; }

        public decimal VatPercent { get; set; }

        public int Amount { get; set; }

        public Order Order { get; set; } = null!;
        public Product? Product { get; set; }
    }
}