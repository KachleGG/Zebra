using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        [Required]
        [StringLength(255)]
        public string AuthorName { get; set; } = string.Empty;

        public string? Message { get; set; }

        public byte Rating { get; set; }

        public DateTime CreatedAt { get; set; }

        public Product Product { get; set; } = null!;
    }
}