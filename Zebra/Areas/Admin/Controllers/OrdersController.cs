using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Orders are read-only in the admin (per the spec). Static shell: views show a sample order.
    [Area("Admin")]
    public class OrdersController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Detail(int id)
        {
            ViewData["Id"] = id;
            return View();
        }
    }
}
