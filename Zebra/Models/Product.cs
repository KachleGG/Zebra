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

        // Customer-facing prices: Price is stored excl. VAT (same formula as the admin order detail).
        public decimal PriceWithVat => Math.Round(Price * (1 + VatPercent / 100), 2);
        public decimal FinalPrice => Math.Round(Price * (1 - DiscountPercent / 100) * (1 + VatPercent / 100), 2);

        public string ImagePath =>
            (Images.FirstOrDefault(i => i.IsPrimary) ?? Images.OrderBy(i => i.SortOrder).FirstOrDefault())?.Path
            ?? "/img/products/bag.jpg";

        public int Stars => Reviews.Count == 0 ? 0 : (int)Math.Round(Reviews.Average(r => r.Rating));
    }
}