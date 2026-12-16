using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Zebra.Models
{
    // One cart row as kept in the session; the product itself is always re-read from the store.
    public record CartLine(int ProductId, string? Size, string? Color, int Amount);

    public record CartItem(int Index, CartLine Line, Product Product)
    {
        public decimal Total => Product.FinalPrice * Line.Amount;
        public string? Variant => string.Join(" / ", new[] { Line.Size, Line.Color }.Where(v => !string.IsNullOrEmpty(v))) is { Length: > 0 } v ? v : null;
    }

    // What the checkout steps collect before the order is written.
    public class CheckoutInfo
    {
        [Required(ErrorMessage = "Enter an email or phone number")]
        [StringLength(255)]
        public string EmailOrPhone { get; set; } = string.Empty;

        public Address Shipping { get; set; } = new();
        public int? ShippingMethodId { get; set; }
    }

    // Lines for the checkout layout's order summary sidebar.
    public record SummaryLine(string Name, string? Variant, string Image, int Amount, decimal Total);
    public record CheckoutSummary(List<SummaryLine> Lines, decimal? Shipping)
    {
        public decimal Subtotal => Lines.Sum(l => l.Total);
        public decimal Total => Subtotal + (Shipping ?? 0);
    }

    public static class SessionStore
    {
        const string CartKey = "cart", CheckoutKey = "checkout";

        public static List<CartLine> GetCart(this ISession s) => Get<List<CartLine>>(s, CartKey) ?? new();
        public static void SaveCart(this ISession s, List<CartLine> lines) => s.SetString(CartKey, JsonSerializer.Serialize(lines));
        public static int CartCount(this ISession s) => s.GetCart().Sum(l => l.Amount);

        public static CheckoutInfo? GetCheckout(this ISession s) => Get<CheckoutInfo>(s, CheckoutKey);
        public static void SaveCheckout(this ISession s, CheckoutInfo info) => s.SetString(CheckoutKey, JsonSerializer.Serialize(info));

        public static void ClearOrder(this ISession s) { s.Remove(CartKey); s.Remove(CheckoutKey); }

        static T? Get<T>(ISession s, string key) => s.GetString(key) is string json ? JsonSerializer.Deserialize<T>(json) : default;

        // Cart rows joined with their products; rows whose product was deleted are dropped.
        public static List<CartItem> LoadCart(this ISession s, MyContext db)
        {
            var lines = s.GetCart();
            var ids = lines.Select(l => l.ProductId).ToList();
            var products = db.Products.Include(p => p.Images).Where(p => ids.Contains(p.Id)).ToDictionary(p => p.Id);
            return lines.Select((l, i) => (l, i))
                .Where(x => products.ContainsKey(x.l.ProductId))
                .Select(x => new CartItem(x.i, x.l, products[x.l.ProductId]))
                .ToList();
        }
    }
}
