using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        private readonly MyContext _context;

        public CategoriesController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Categories";
            var categories = _context.Categories
                .OrderBy(c => c.Id)
                .ToList()
                .Select(c => new { Id = c.Id, Name = c.Name });
            return View("Lookup", categories);
        }

        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            if (id == null)
            {
                var category = new Category { Name = name };
                _context.Categories.Add(category);
            }
            else
            {
                var category = _context.Categories.Find(id);
                if (category == null) return NotFound();
                category.Name = name;
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();
            _context.Categories.Remove(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }

    public class LookupRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
