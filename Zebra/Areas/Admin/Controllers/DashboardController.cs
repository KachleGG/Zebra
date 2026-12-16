using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly MyContext _context;

        public DashboardController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard";
            
            var stats = new (string Label, string Value)[]
            {
                ("Products", _context.Products.Count().ToString()),
                ("Categories", _context.Categories.Count().ToString()),
                ("New orders", _context.Orders.Count(o => o.Status == "new").ToString()),
                ("Out of stock", _context.Products.Count(p => p.StockedAmount == 0).ToString())
            };
            
            ViewBag.Stats = stats;
            
            var latestOrders = _context.Orders
                .Include(o => o.ShippingMethod)
                .Include(o => o.PaymentType)
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .ToList();
            
            return View(latestOrders);
        }
    }
}
