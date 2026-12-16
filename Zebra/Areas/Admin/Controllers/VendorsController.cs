using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: sample rows instead of MyContext.Vendors. Save/Delete only redirect back.
    [Area("Admin")]
    public class VendorsController : Controller
    {
        private static readonly (int Id, string Name)[] SampleRows = { (1, "Debra"), (2, "Urban Style"), (3, "Leather Co.") };

        public IActionResult Index()
        {
            ViewData["Title"] = "Vendors";
            return View("Lookup", SampleRows); // Views/Shared/Lookup.cshtml
        }

        // id == null -> new row, otherwise rename row id.
        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            // MyContext: add or update the row in Vendors, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the row from Vendors, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }
    }
}
