using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Controllers
{
    public class ProductsController : Controller
    {
        private readonly MyContext _db;

        public ProductsController(MyContext db) => _db = db;

        public IActionResult Index(int? category, string? q, int[] vendor, int[] color, int[] size, int[] tag,
            string sort = "new", int show = 9, int page = 1)
        {
            var query = _db.Products
                .Include(p => p.Images).Include(p => p.Reviews)
                .Include(p => p.ProductCategories).Include(p => p.ColorProducts)
                .Include(p => p.SizeProducts).Include(p => p.TagProducts)
                .AsQueryable();

            if (category != null) query = query.Where(p => p.ProductCategories.Any(pc => pc.CategoryId == category));
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();
                query = query.Where(p => p.Name.ToLower().Contains(term) || (p.Description ?? "").ToLower().Contains(term));
            }
            if (vendor.Length > 0) query = query.Where(p => p.VendorId != null && vendor.Contains(p.VendorId.Value));
            if (color.Length > 0) query = query.Where(p => p.ColorProducts.Any(x => color.Contains(x.ColorId)));
            if (size.Length > 0) query = query.Where(p => p.SizeProducts.Any(x => size.Contains(x.SizeId)));
            if (tag.Length > 0) query = query.Where(p => p.TagProducts.Any(x => tag.Contains(x.TagId)));

            var list = query.ToList();
            list = sort switch
            {
                "price-asc" => list.OrderBy(p => p.FinalPrice).ToList(),
                "price-desc" => list.OrderByDescending(p => p.FinalPrice).ToList(),
                "name" => list.OrderBy(p => p.Name).ToList(),
                _ => list.OrderByDescending(p => p.CreatedAt).ToList(),
            };

            show = show is 9 or 12 or 24 ? show : 9;
            var pages = Math.Max(1, (int)Math.Ceiling(list.Count / (double)show));
            page = Math.Clamp(page, 1, pages);

            var current = category == null ? null : _db.Categories.Find(category);
            ViewData["Title"] = current?.Name ?? (string.IsNullOrWhiteSpace(q) ? "Shop" : $"Search: {q}");

            return View(new ProductListModel
            {
                Products = list.Skip((page - 1) * show).Take(show).ToList(),
                Total = list.Count,
                Page = page,
                Pages = pages,
                Show = show,
                Sort = sort,
                Q = q,
                Category = category,
                Categories = _db.Categories.Include(c => c.ProductCategories).OrderBy(c => c.Name).ToList(),
                Vendors = _db.Vendors.OrderBy(v => v.Name).ToList(),
                Colors = _db.Colors.OrderBy(c => c.Name).ToList(),
                Sizes = _db.Sizes.OrderBy(s => s.Id).ToList(),
                Tags = _db.Tags.OrderBy(t => t.Name).ToList(),
                VendorIds = vendor, ColorIds = color, SizeIds = size, TagIds = tag,
            });
        }

        public IActionResult Detail(int id, int? img)
        {
            var product = _db.Products
                .Include(p => p.Images).Include(p => p.Vendor)
                .Include(p => p.Reviews)
                .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
                .Include(p => p.SizeProducts).ThenInclude(x => x.Size)
                .Include(p => p.ColorProducts).ThenInclude(x => x.Color)
                .Include(p => p.TagProducts).ThenInclude(x => x.Tag)
                .FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            var catIds = product.ProductCategories.Select(pc => pc.CategoryId).ToList();
            ViewBag.Related = _db.Products
                .Include(p => p.Images).Include(p => p.Reviews)
                .Where(p => p.Id != id && p.ProductCategories.Any(pc => catIds.Contains(pc.CategoryId)))
                .OrderByDescending(p => p.CreatedAt).Take(4).ToList();
            ViewBag.MainImage = product.Images.FirstOrDefault(i => i.Id == img)?.Path ?? product.ImagePath;
            ViewData["Title"] = product.Name;
            return View(product);
        }

        [HttpPost]
        public IActionResult Review(int id, string authorName, string? message, byte rating)
        {
            if (!_db.Products.Any(p => p.Id == id)) return NotFound();
            if (string.IsNullOrWhiteSpace(authorName) || rating is < 1 or > 5)
            {
                TempData["ReviewError"] = "Fill in your name and pick a rating from 1 to 5.";
            }
            else
            {
                _db.Reviews.Add(new Review
                {
                    ProductId = id,
                    AuthorName = authorName.Trim()[..Math.Min(authorName.Trim().Length, 255)],
                    Message = message,
                    Rating = rating,
                    CreatedAt = DateTime.Now,
                });
                _db.SaveChanges();
            }
            return Redirect(Url.Action(nameof(Detail), new { id }) + "#reviews");
        }
    }

    public class ProductListModel
    {
        public List<Product> Products { get; set; } = new();
        public int Total { get; set; }
        public int Page { get; set; }
        public int Pages { get; set; }
        public int Show { get; set; }
        public string Sort { get; set; } = "new";
        public string? Q { get; set; }
        public int? Category { get; set; }
        public List<Category> Categories { get; set; } = new();
        public List<Vendor> Vendors { get; set; } = new();
        public List<Color> Colors { get; set; } = new();
        public List<Size> Sizes { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();
        public int[] VendorIds { get; set; } = [];
        public int[] ColorIds { get; set; } = [];
        public int[] SizeIds { get; set; } = [];
        public int[] TagIds { get; set; } = [];
    }
}
