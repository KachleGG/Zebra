using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Controllers
{
    // Guest checkout in three steps; the order is written (and stock lowered) on the last one.
    public class CheckoutController : Controller
    {
        private const string LastOrderKey = "lastOrder";
        private readonly MyContext _db;

        public CheckoutController(MyContext db) => _db = db;

        public IActionResult Information()
        {
            var cart = HttpContext.Session.LoadCart(_db);
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");
            SetSummary(cart, null);
            return View(HttpContext.Session.GetCheckout() ?? new CheckoutInfo { Shipping = { Country = "Czechia" } });
        }

        [HttpPost]
        public IActionResult Information(CheckoutInfo info)
        {
            var cart = HttpContext.Session.LoadCart(_db);
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");
            if (!ModelState.IsValid)
            {
                SetSummary(cart, null);
                return View(info);
            }
            info.ShippingMethodId = HttpContext.Session.GetCheckout()?.ShippingMethodId;
            HttpContext.Session.SaveCheckout(info);
            return RedirectToAction(nameof(Shipping));
        }

        public IActionResult Shipping()
        {
            var cart = HttpContext.Session.LoadCart(_db);
            var info = HttpContext.Session.GetCheckout();
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");
            if (info == null) return RedirectToAction(nameof(Information));

            var methods = _db.ShippingMethods.OrderBy(m => m.Id).ToList();
            ViewBag.Methods = methods;
            SetSummary(cart, methods.FirstOrDefault(m => m.Id == info.ShippingMethodId));
            return View(info);
        }

        [HttpPost]
        public IActionResult Shipping(int shippingMethodId)
        {
            var info = HttpContext.Session.GetCheckout();
            if (info == null) return RedirectToAction(nameof(Information));
            if (_db.ShippingMethods.Find(shippingMethodId) == null) return RedirectToAction(nameof(Shipping));
            info.ShippingMethodId = shippingMethodId;
            HttpContext.Session.SaveCheckout(info);
            return RedirectToAction(nameof(Payment));
        }

        public IActionResult Payment()
        {
            var cart = HttpContext.Session.LoadCart(_db);
            var info = HttpContext.Session.GetCheckout();
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");
            var method = info?.ShippingMethodId is int mid ? _db.ShippingMethods.Find(mid) : null;
            if (info == null) return RedirectToAction(nameof(Information));
            if (method == null) return RedirectToAction(nameof(Shipping));

            ViewBag.Method = method;
            ViewBag.PaymentTypes = _db.PaymentTypes.OrderBy(p => p.Id).ToList();
            SetSummary(cart, method);
            return View(info);
        }

        [HttpPost]
        public IActionResult Payment(int paymentTypeId, bool sameBilling, [Bind(Prefix = "Billing")] Address billing)
        {
            var cart = HttpContext.Session.LoadCart(_db);
            var info = HttpContext.Session.GetCheckout();
            if (cart.Count == 0) return RedirectToAction("Index", "Cart");
            var method = info?.ShippingMethodId is int mid ? _db.ShippingMethods.Find(mid) : null;
            if (info == null) return RedirectToAction(nameof(Information));
            if (method == null) return RedirectToAction(nameof(Shipping));
            var payment = _db.PaymentTypes.Find(paymentTypeId);

            if (sameBilling)
                foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Billing")).ToList()) ModelState.Remove(key);
            if (payment == null) ModelState.AddModelError("paymentTypeId", "Choose a payment method");
            if (!ModelState.IsValid)
            {
                ViewBag.Method = method;
                ViewBag.PaymentTypes = _db.PaymentTypes.OrderBy(p => p.Id).ToList();
                ViewBag.Billing = billing;
                SetSummary(cart, method);
                return View(info);
            }

            // Re-check stock against the live numbers: someone else may have bought the last piece.
            foreach (var group in cart.GroupBy(c => c.Product.Id))
            {
                var product = group.First().Product;
                if (group.Sum(c => c.Line.Amount) > product.StockedAmount)
                {
                    TempData["CartError"] = $"Only {product.StockedAmount} × \"{product.Name}\" left in stock. Please update your cart.";
                    return RedirectToAction("Index", "Cart");
                }
            }

            var shipTo = info.Shipping;
            shipTo.Id = 0;
            billing.Id = 0;
            var order = new Order
            {
                EmailOrPhone = info.EmailOrPhone,
                ShippingMethod = method,
                PaymentType = payment!,
                ShippingAddress = shipTo,
                // Same entity for both = same id, which the admin shows as "Same as shipping address".
                BillingAddress = sameBilling ? shipTo : billing,
                ShippingPrice = method.Price,
                Status = "new",
                CreatedAt = DateTime.Now,
            };
            foreach (var item in cart)
            {
                order.OrderProducts.Add(new OrderProduct
                {
                    ProductId = item.Product.Id,
                    ProductName = item.Product.Name,
                    Size = item.Line.Size,
                    Color = item.Line.Color,
                    UnitPrice = item.Product.Price,
                    DiscountPercent = item.Product.DiscountPercent,
                    VatPercent = item.Product.VatPercent,
                    Amount = item.Line.Amount,
                });
                item.Product.StockedAmount -= item.Line.Amount;
            }
            order.TotalPrice = cart.Sum(c => c.Total) + method.Price;
            _db.Orders.Add(order);
            _db.SaveChanges();

            HttpContext.Session.ClearOrder();
            HttpContext.Session.SetInt32(LastOrderKey, order.Id);
            return RedirectToAction(nameof(Complete), new { id = order.Id });
        }

        public IActionResult Complete(int id)
        {
            // Only the browser that placed the order may see its personal details.
            if (HttpContext.Session.GetInt32(LastOrderKey) != id) return RedirectToAction("Index", "Home");
            var order = _db.Orders
                .Include(o => o.ShippingMethod).Include(o => o.PaymentType)
                .Include(o => o.ShippingAddress).Include(o => o.BillingAddress)
                .Include(o => o.OrderProducts).ThenInclude(op => op.Product).ThenInclude(p => p!.Images)
                .FirstOrDefault(o => o.Id == id);
            if (order == null) return NotFound();

            ViewData["Summary"] = new CheckoutSummary(order.OrderProducts.Select(op => new SummaryLine(
                op.ProductName,
                string.Join(" / ", new[] { op.Size, op.Color }.Where(v => !string.IsNullOrEmpty(v))),
                op.Product?.ImagePath ?? "/img/products/bag.jpg",
                op.Amount,
                Math.Round(op.UnitPrice * (1 - op.DiscountPercent / 100) * (1 + op.VatPercent / 100), 2) * op.Amount)).ToList(),
                order.ShippingPrice);
            return View(order);
        }

        private void SetSummary(List<CartItem> cart, ShippingMethod? method) =>
            ViewData["Summary"] = new CheckoutSummary(
                cart.Select(c => new SummaryLine(c.Product.Name, c.Variant, c.Product.ImagePath, c.Line.Amount, c.Total)).ToList(),
                method?.Price);
    }
}
