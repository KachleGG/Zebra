using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class Size
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public ICollection<SizeProduct> SizeProducts { get; set; } = new List<SizeProduct>();
    }
}