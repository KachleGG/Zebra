using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PaymentTypesController : Controller
    {
        private readonly MyContext _context;

        public PaymentTypesController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Payment types";
            var types = _context.PaymentTypes
                .OrderBy(pt => pt.Id)
                .ToList()
                .Select(pt => new { Id = pt.Id, Name = pt.Name });
            return View("Lookup", types);
        }

        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            if (id == null)
            {
                var type = new PaymentType { Name = name };
                _context.PaymentTypes.Add(type);
            }
            else
            {
                var type = _context.PaymentTypes.Find(id);
                if (type == null) return NotFound();
                type.Name = name;
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var type = _context.PaymentTypes.Find(id);
            if (type == null) return NotFound();
            _context.PaymentTypes.Remove(type);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
