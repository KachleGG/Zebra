using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ColorsController : Controller
    {
        private readonly MyContext _context;

        public ColorsController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Colors";
            var colors = _context.Colors
                .OrderBy(c => c.Id)
                .ToList()
                .Select(c => new { Id = c.Id, Name = c.Name });
            return View("Lookup", colors);
        }

        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            if (id == null)
            {
                var color = new Color { Name = name };
                _context.Colors.Add(color);
            }
            else
            {
                var color = _context.Colors.Find(id);
                if (color == null) return NotFound();
                color.Name = name;
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var color = _context.Colors.Find(id);
            if (color == null) return NotFound();
            _context.Colors.Remove(color);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
