using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: sample rows instead of MyContext.Sizes. Save/Delete only redirect back.
    [Area("Admin")]
    public class SizesController : Controller
    {
        private static readonly (int Id, string Name)[] SampleRows = { (1, "XS"), (2, "S"), (3, "M"), (4, "L"), (5, "XL") };

        public IActionResult Index()
        {
            ViewData["Title"] = "Sizes";
            return View("Lookup", SampleRows); // Views/Shared/Lookup.cshtml
        }

        // id == null -> new row, otherwise rename row id.
        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            // MyContext: add or update the row in Sizes, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the row from Sizes, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }
    }
}
