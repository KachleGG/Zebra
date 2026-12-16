using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Controllers
{
    public class CartController : Controller
    {
        private readonly MyContext _db;

        public CartController(MyContext db) => _db = db;

        public IActionResult Index()
        {
            ViewData["Title"] = "Your Shopping Cart";
            return View(HttpContext.Session.LoadCart(_db));
        }

        [HttpPost]
        public IActionResult Add(int productId, int amount = 1, string? size = null, string? color = null, bool buyNow = false)
        {
            var product = _db.Products
                .Include(p => p.SizeProducts).ThenInclude(x => x.Size)
                .Include(p => p.ColorProducts).ThenInclude(x => x.Color)
                .FirstOrDefault(p => p.Id == productId);
            if (product == null) return NotFound();

            // Only accept a variant the product really has; ignore one it doesn't offer.
            var sizes = product.SizeProducts.Select(x => x.Size.Name).ToList();
            var colors = product.ColorProducts.Select(x => x.Color.Name).ToList();
            size = sizes.Contains(size ?? "") ? size : sizes.FirstOrDefault();
            color = colors.Contains(color ?? "") ? color : colors.FirstOrDefault();

            var cart = HttpContext.Session.GetCart();
            var inCart = cart.Where(l => l.ProductId == productId).Sum(l => l.Amount);
            amount = Math.Min(Math.Max(amount, 1), product.StockedAmount - inCart);
            if (amount <= 0)
            {
                TempData["CartError"] = $"Sorry, \"{product.Name}\" has no more pieces in stock.";
                return RedirectToAction("Detail", "Products", new { id = productId });
            }

            var i = cart.FindIndex(l => l.ProductId == productId && l.Size == size && l.Color == color);
            if (i >= 0) cart[i] = cart[i] with { Amount = cart[i].Amount + amount };
            else cart.Add(new CartLine(productId, size, color, amount));
            HttpContext.Session.SaveCart(cart);

            return buyNow ? RedirectToAction("Information", "Checkout") : RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Update(Dictionary<int, int> amounts)
        {
            var cart = HttpContext.Session.GetCart();
            var stock = _db.Products.ToDictionary(p => p.Id, p => p.StockedAmount);
            var updated = new List<CartLine>();
            for (var i = 0; i < cart.Count; i++)
            {
                var amount = amounts.GetValueOrDefault(i, cart[i].Amount);
                if (amount <= 0 || !stock.TryGetValue(cart[i].ProductId, out var left)) continue;
                // Cap at what's left after the earlier rows of the same product.
                left -= updated.Where(l => l.ProductId == cart[i].ProductId).Sum(l => l.Amount);
                if (amount > left) TempData["CartError"] = "Some quantities were lowered to what we have in stock.";
                if (left > 0) updated.Add(cart[i] with { Amount = Math.Min(amount, left) });
            }
            HttpContext.Session.SaveCart(updated);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Remove(int index)
        {
            var cart = HttpContext.Session.GetCart();
            if (index >= 0 && index < cart.Count) cart.RemoveAt(index);
            HttpContext.Session.SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.SaveCart(new());
            return RedirectToAction(nameof(Index));
        }
    }
}
