using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    // Orders are read-only in the admin.
    [Area("Admin")]
    public class OrdersController : Controller
    {
        private readonly MyContext _context;

        public OrdersController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Orders";
            var orders = _context.Orders
                .Include(o => o.ShippingMethod)
                .Include(o => o.PaymentType)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();
            return View(orders);
        }

        public IActionResult Detail(int id)
        {
            var order = _context.Orders
                .Include(o => o.ShippingMethod)
                .Include(o => o.PaymentType)
                .Include(o => o.ShippingAddress)
                .Include(o => o.BillingAddress)
                .Include(o => o.OrderProducts)
                .ThenInclude(op => op.Product)
                .FirstOrDefault(o => o.Id == id);
            
            if (order == null) return NotFound();
            
            ViewData["Title"] = $"Order #{id}";
            return View(order);
        }
    }
}
