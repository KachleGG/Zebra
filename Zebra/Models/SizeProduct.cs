namespace Zebra.Models
{
    // Junction table: products ↔ sizes.
    // The table has an explicit int Id (not auto-increment) — assigned in the DbContext.
    public class SizeProduct
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int SizeId { get; set; }

        public Product Product { get; set; } = null!;
        public Size Size { get; set; } = null!;
    }
}