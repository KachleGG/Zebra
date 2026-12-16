using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: the view shows sample reviews. Admin can only delete them.
    [Area("Admin")]
    public class ReviewsController : Controller
    {
        public IActionResult Index() => View();

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the review, then SaveChanges().
            return RedirectToAction(nameof(Index));
        }
    }
}
