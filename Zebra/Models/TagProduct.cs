namespace Zebra.Models
{
    // Junction table: products ↔ tags.
    // The table has an explicit int Id (not auto-increment) — assigned in the DbContext.
    public class TagProduct
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int TagId { get; set; }

        public Product Product { get; set; } = null!;
        public Tag Tag { get; set; } = null!;
    }
}