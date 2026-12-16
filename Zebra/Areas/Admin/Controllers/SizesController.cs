using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SizesController : Controller
    {
        private readonly MyContext _context;

        public SizesController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Sizes";
            var sizes = _context.Sizes
                .OrderBy(s => s.Id)
                .ToList()
                .Select(s => new { Id = s.Id, Name = s.Name });
            return View("Lookup", sizes);
        }

        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            if (id == null)
            {
                var size = new Size { Name = name };
                _context.Sizes.Add(size);
            }
            else
            {
                var size = _context.Sizes.Find(id);
                if (size == null) return NotFound();
                size.Name = name;
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var size = _context.Sizes.Find(id);
            if (size == null) return NotFound();
            _context.Sizes.Remove(size);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
