using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyContext _db;

        public HomeController(MyContext db) => _db = db;

        public IActionResult Index()
        {
            var products = _db.Products.Include(p => p.Images).Include(p => p.Reviews).ToList();
            var sold = _db.OrderProducts.Where(op => op.ProductId != null).AsEnumerable()
                .GroupBy(op => op.ProductId!.Value)
                .ToDictionary(g => g.Key, g => g.Sum(op => op.Amount));

            ViewBag.Arrivals = products.OrderByDescending(p => p.CreatedAt).Take(8).ToList();
            ViewBag.Lists = new (string Title, List<Product> Items)[]
            {
                ("Top Rated", products.OrderByDescending(p => p.Reviews.Count == 0 ? 0 : p.Reviews.Average(r => r.Rating)).Take(3).ToList()),
                ("On Sale", products.Where(p => p.DiscountPercent > 0).OrderByDescending(p => p.DiscountPercent).Take(3).ToList()),
                ("Bestseller Products", products.OrderByDescending(p => sold.GetValueOrDefault(p.Id)).ThenBy(p => p.Name).Take(3).ToList()),
            };
            ViewBag.Categories = _db.Categories.OrderBy(c => c.Name).ToList();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
