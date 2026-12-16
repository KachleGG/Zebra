using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: sample rows instead of MyContext.Categories. Save/Delete only redirect back.
    [Area("Admin")]
    public class CategoriesController : Controller
    {
        private static readonly (int Id, string Name)[] SampleRows = { (1, "Women"), (2, "Men"), (3, "Bags"), (4, "Shoes"), (5, "Accessories") };

        public IActionResult Index()
        {
            ViewData["Title"] = "Categories";
            return View("Lookup", SampleRows); // Views/Shared/Lookup.cshtml
        }

        // id == null -> new row, otherwise rename row id.
        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            // MyContext: add or update the row in Categories, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the row from Categories, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }
    }
}
