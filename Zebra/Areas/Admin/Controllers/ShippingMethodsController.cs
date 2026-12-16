using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ShippingMethodsController : Controller
    {
        private readonly MyContext _context;

        public ShippingMethodsController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Shipping methods";
            var methods = _context.ShippingMethods
                .OrderBy(sm => sm.Id)
                .ToList()
                .Select(sm => new { Id = sm.Id, Name = sm.Name, Price = sm.Price });
            return View(methods);
        }

        [HttpPost]
        public IActionResult Save(int? id, string name, decimal price)
        {
            if (id == null)
            {
                var method = new ShippingMethod { Name = name, Price = price };
                _context.ShippingMethods.Add(method);
            }
            else
            {
                var method = _context.ShippingMethods.Find(id);
                if (method == null) return NotFound();
                method.Name = name;
                method.Price = price;
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var method = _context.ShippingMethods.Include(x => x.Orders).FirstOrDefault(x => x.Id == id);
            if (method == null) return NotFound();
            if (method.Orders.Count > 0)
            {
                TempData["Error"] = $"This shipping method is used by {method.Orders.Count} order(s) and can't be deleted.";
                return RedirectToAction(nameof(Index));
            }
            _context.ShippingMethods.Remove(method);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
