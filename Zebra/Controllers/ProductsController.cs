using Microsoft.AspNetCore.Mvc;

namespace Zebra.Controllers
{
    // Static shell: every action just renders its view.
    public class ProductsController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Detail() => View();
    }
}
