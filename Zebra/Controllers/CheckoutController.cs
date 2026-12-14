using Microsoft.AspNetCore.Mvc;

namespace Zebra.Controllers
{
    // Static shell: every action just renders its view.
    public class CheckoutController : Controller
    {
        public IActionResult Information() => View();
        public IActionResult Shipping() => View();
        public IActionResult Payment() => View();
        public IActionResult Complete() => View();
    }
}
