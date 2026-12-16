using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal DiscountPercent { get; set; }

        public decimal VatPercent { get; set; }

        public int StockedAmount { get; set; }

        public int? VendorId { get; set; }

        [StringLength(64)]
        public string? Sku { get; set; }

        public DateTime CreatedAt { get; set; }

        public Vendor? Vendor { get; set; }

        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
        public ICollection<SizeProduct> SizeProducts { get; set; } = new List<SizeProduct>();
        public ICollection<ColorProduct> ColorProducts { get; set; } = new List<ColorProduct>();
        public ICollection<TagProduct> TagProducts { get; set; } = new List<TagProduct>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}