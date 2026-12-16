using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        [Required]
        [StringLength(500)]
        public string Path { get; set; } = string.Empty;

        public bool IsPrimary { get; set; }

        public int SortOrder { get; set; }

        public Product Product { get; set; } = null!;
    }
}