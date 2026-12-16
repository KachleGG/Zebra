using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: sample rows instead of MyContext.Colors. Save/Delete only redirect back.
    [Area("Admin")]
    public class ColorsController : Controller
    {
        private static readonly (int Id, string Name)[] SampleRows = { (1, "Black"), (2, "White"), (3, "Pink"), (4, "Blue") };

        public IActionResult Index()
        {
            ViewData["Title"] = "Colors";
            return View("Lookup", SampleRows); // Views/Shared/Lookup.cshtml
        }

        // id == null -> new row, otherwise rename row id.
        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            // MyContext: add or update the row in Colors, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the row from Colors, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }
    }
}
