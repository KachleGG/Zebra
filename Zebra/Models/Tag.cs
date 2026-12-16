using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class Tag
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public ICollection<TagProduct> TagProducts { get; set; } = new List<TagProduct>();
    }
}