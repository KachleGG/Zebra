using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VendorsController : Controller
    {
        private readonly MyContext _context;

        public VendorsController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Vendors";
            var vendors = _context.Vendors
                .OrderBy(v => v.Id)
                .ToList()
                .Select(v => new { Id = v.Id, Name = v.Name });
            return View("Lookup", vendors);
        }

        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            if (id == null)
            {
                var vendor = new Vendor { Name = name };
                _context.Vendors.Add(vendor);
            }
            else
            {
                var vendor = _context.Vendors.Find(id);
                if (vendor == null) return NotFound();
                vendor.Name = name;
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var vendor = _context.Vendors.Find(id);
            if (vendor == null) return NotFound();
            _context.Vendors.Remove(vendor);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
