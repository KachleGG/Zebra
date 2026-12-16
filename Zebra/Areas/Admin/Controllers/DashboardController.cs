using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: the view shows sample numbers.
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
    }
}
