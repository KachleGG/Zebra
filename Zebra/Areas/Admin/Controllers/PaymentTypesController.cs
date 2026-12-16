using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: sample rows instead of MyContext.PaymentTypes. Save/Delete only redirect back.
    [Area("Admin")]
    public class PaymentTypesController : Controller
    {
        private static readonly (int Id, string Name)[] SampleRows = { (1, "Credit card"), (2, "Bank transfer"), (3, "Cash on delivery") };

        public IActionResult Index()
        {
            ViewData["Title"] = "Payment types";
            return View("Lookup", SampleRows); // Views/Shared/Lookup.cshtml
        }

        // id == null -> new row, otherwise rename row id.
        [HttpPost]
        public IActionResult Save(int? id, string name)
        {
            // MyContext: add or update the row in PaymentTypes, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the row from PaymentTypes, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }
    }
}
