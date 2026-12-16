using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TagsController : Controller
    {
        private readonly MyContext _context;

        public TagsController(MyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Tags";
            var tags = _context.Tags
                .OrderBy(t => t.Id)
                .ToList()
                .Select(t => new { Id = t.Id, Name = t.Name });
            return View("Lookup", tags);
        }

        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            if (id == null)
            {
                var tag = new Tag { Name = name };
                _context.Tags.Add(tag);
            }
            else
            {
                var tag = _context.Tags.Find(id);
                if (tag == null) return NotFound();
                tag.Name = name;
            }
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var tag = _context.Tags.Find(id);
            if (tag == null) return NotFound();
            _context.Tags.Remove(tag);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
