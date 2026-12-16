using System.ComponentModel.DataAnnotations;

namespace Zebra.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string EmailOrPhone { get; set; } = string.Empty;

        public int ShippingMethodId { get; set; }

        public int PaymentTypeId { get; set; }

        public int ShippingAddressId { get; set; }

        public int BillingAddressId { get; set; }

        public decimal ShippingPrice { get; set; }

        public decimal TotalPrice { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "new";

        public DateTime CreatedAt { get; set; }

        public ShippingMethod ShippingMethod { get; set; } = null!;
        public PaymentType PaymentType { get; set; } = null!;
        public Address ShippingAddress { get; set; } = null!;
        public Address BillingAddress { get; set; } = null!;

        public ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
    }
}