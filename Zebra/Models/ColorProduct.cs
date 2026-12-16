namespace Zebra.Models
{
    // Junction table: products ↔ colors.
    // The table has an explicit int Id (not auto-increment) — assigned in the DbContext.
    public class ColorProduct
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int ColorId { get; set; }

        public Product Product { get; set; } = null!;
        public Color Color { get; set; } = null!;
    }
}