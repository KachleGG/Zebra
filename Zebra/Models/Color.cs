using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class Color
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public ICollection<ColorProduct> ColorProducts { get; set; } = new List<ColorProduct>();
    }
}