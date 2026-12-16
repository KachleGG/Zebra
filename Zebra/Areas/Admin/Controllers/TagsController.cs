using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: sample rows instead of MyContext.Tags. Save/Delete only redirect back.
    [Area("Admin")]
    public class TagsController : Controller
    {
        private static readonly (int Id, string Name)[] SampleRows = { (1, "New"), (2, "Sale"), (3, "Summer") };

        public IActionResult Index()
        {
            ViewData["Title"] = "Tags";
            return View("Lookup", SampleRows); // Views/Shared/Lookup.cshtml
        }

        // id == null -> new row, otherwise rename row id.
        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            // MyContext: add or update the row in Tags, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the row from Tags, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }
    }
}
