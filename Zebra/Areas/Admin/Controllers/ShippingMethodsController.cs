using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: the view shows sample rows. Save/Delete only redirect back.
    [Area("Admin")]
    public class ShippingMethodsController : Controller
    {
        public IActionResult Index() => View();

        // id == null -> new row, otherwise update row id.
        [HttpPost]
        public IActionResult Save(int? id, string name, decimal price)
        {
            // MyContext: add or update the row in ShippingMethods, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the row. The DB refuses if an order still uses this method.
            return RedirectToAction(nameof(Index));
        }
    }
}
