using Microsoft.AspNetCore.Mvc;

namespace Zebra.Areas.Admin.Controllers
{
    // Static shell: views show sample data. Save/Delete only redirect back.
    [Area("Admin")]
    public class ProductsController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Create() => View("Form");

        public IActionResult Edit(int id)
        {
            ViewData["Id"] = id;
            return View("Form");
        }

        // id == null -> new product, otherwise update product id.
        // Field names match the products columns in PascalCase (Name, Price, DiscountPercent, ...).
        [HttpPost]
        public IActionResult Save(int? id, int[] categoryIds, int[] sizeIds, int[] colorIds, int[] tagIds,
                                  List<IFormFile> images, int? primaryImageId, int[] deleteImageIds)
        {
            // MyContext: save the product, replace its category/size/color/tag links,
            // store uploaded images (product_images), set the primary one, delete the ticked ones.
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            // MyContext: remove the product (links, images and reviews cascade in the DB).
            return RedirectToAction(nameof(Index));
        }
    }
}
