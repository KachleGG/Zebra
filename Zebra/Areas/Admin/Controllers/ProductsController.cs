using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly MyContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductsController(MyContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Products";
            var products = _context.Products
                .Include(p => p.Images)
                .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
            return View(products);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "New product";
            return View("Form", GetFormData(null));
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products
                .Include(p => p.Images)
                .Include(p => p.ProductCategories)
                .Include(p => p.SizeProducts)
                .Include(p => p.ColorProducts)
                .Include(p => p.TagProducts)
                .FirstOrDefault(p => p.Id == id);
            
            if (product == null) return NotFound();
            
            ViewData["Title"] = "Edit product";
            return View("Form", GetFormData(product));
        }

        [HttpPost]
        public async Task<IActionResult> Save(int? id, string Name, string? Description, decimal Price, 
            decimal DiscountPercent, decimal VatPercent, int StockedAmount, string? Sku, int? VendorId,
            int[]? categoryIds, int[]? sizeIds, int[]? colorIds, int[]? tagIds,
            List<IFormFile>? images, int? primaryImageId, int[]? deleteImageIds)
        {
            Product product;
            
            if (id == null)
            {
                product = new Product
                {
                    Name = Name,
                    Description = Description,
                    Price = Price,
                    DiscountPercent = DiscountPercent,
                    VatPercent = VatPercent,
                    StockedAmount = StockedAmount,
                    Sku = Sku,
                    VendorId = VendorId,
                    CreatedAt = DateTime.Now
                };
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
            }
            else
            {
                product = _context.Products.Include(p => p.Images).FirstOrDefault(p => p.Id == id);
                if (product == null) return NotFound();
                
                product.Name = Name;
                product.Description = Description;
                product.Price = Price;
                product.DiscountPercent = DiscountPercent;
                product.VatPercent = VatPercent;
                product.StockedAmount = StockedAmount;
                product.Sku = Sku;
                product.VendorId = VendorId;
            }

            // Update category links
            if (id != null)
            {
                var oldCategories = _context.ProductCategories.Where(pc => pc.ProductId == product.Id).ToList();
                _context.ProductCategories.RemoveRange(oldCategories);
            }
            if (categoryIds != null && categoryIds.Length > 0)
            {
                var nextId = _context.ProductCategories.Any() ? _context.ProductCategories.Max(pc => pc.Id) + 1 : 1;
                foreach (var catId in categoryIds)
                {
                    _context.ProductCategories.Add(new ProductCategory 
                    { 
                        Id = nextId++, 
                        ProductId = product.Id, 
                        CategoryId = catId 
                    });
                }
            }

            // Update size links
            if (id != null)
            {
                var oldSizes = _context.SizeProducts.Where(sp => sp.ProductId == product.Id).ToList();
                _context.SizeProducts.RemoveRange(oldSizes);
            }
            if (sizeIds != null && sizeIds.Length > 0)
            {
                var nextId = _context.SizeProducts.Any() ? _context.SizeProducts.Max(sp => sp.Id) + 1 : 1;
                foreach (var sizeId in sizeIds)
                {
                    _context.SizeProducts.Add(new SizeProduct 
                    { 
                        Id = nextId++, 
                        ProductId = product.Id, 
                        SizeId = sizeId 
                    });
                }
            }

            // Update color links
            if (id != null)
            {
                var oldColors = _context.ColorProducts.Where(cp => cp.ProductId == product.Id).ToList();
                _context.ColorProducts.RemoveRange(oldColors);
            }
            if (colorIds != null && colorIds.Length > 0)
            {
                var nextId = _context.ColorProducts.Any() ? _context.ColorProducts.Max(cp => cp.Id) + 1 : 1;
                foreach (var colorId in colorIds)
                {
                    _context.ColorProducts.Add(new ColorProduct 
                    { 
                        Id = nextId++, 
                        ProductId = product.Id, 
                        ColorId = colorId 
                    });
                }
            }

            // Update tag links
            if (id != null)
            {
                var oldTags = _context.TagProducts.Where(tp => tp.ProductId == product.Id).ToList();
                _context.TagProducts.RemoveRange(oldTags);
            }
            if (tagIds != null && tagIds.Length > 0)
            {
                var nextId = _context.TagProducts.Any() ? _context.TagProducts.Max(tp => tp.Id) + 1 : 1;
                foreach (var tagId in tagIds)
                {
                    _context.TagProducts.Add(new TagProduct 
                    { 
                        Id = nextId++, 
                        ProductId = product.Id, 
                        TagId = tagId 
                    });
                }
            }

            // Handle image deletions
            if (deleteImageIds != null && deleteImageIds.Length > 0)
            {
                var toDelete = _context.ProductImages.Where(pi => deleteImageIds.Contains(pi.Id)).ToList();
                _context.ProductImages.RemoveRange(toDelete);
            }

            // Handle new image uploads
            if (images != null && images.Count > 0)
            {
                var uploadsPath = Path.Combine(_env.WebRootPath, "img", "products");
                Directory.CreateDirectory(uploadsPath);
                
                var nextSortOrder = product.Images.Any() ? product.Images.Max(i => i.SortOrder) + 1 : 0;
                var firstImage = true;
                
                foreach (var image in images)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                    var filePath = Path.Combine(uploadsPath, fileName);
                    
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }
                    
                    var productImage = new ProductImage
                    {
                        ProductId = product.Id,
                        Path = $"/img/products/{fileName}",
                        IsPrimary = firstImage,
                        SortOrder = nextSortOrder++
                    };
                    _context.ProductImages.Add(productImage);
                    firstImage = false;
                }
            }

            // Set primary image if specified
            if (primaryImageId != null)
            {
                var allImages = _context.ProductImages.Where(pi => pi.ProductId == product.Id).ToList();
                foreach (var img in allImages)
                {
                    img.IsPrimary = img.Id == primaryImageId;
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private ProductFormData GetFormData(Product? product)
        {
            var vendors = _context.Vendors.ToList();
            var categories = _context.Categories.ToList();
            var sizes = _context.Sizes.ToList();
            var colors = _context.Colors.ToList();
            var tags = _context.Tags.ToList();
            
            int[] checkedCategoryIds = product?.ProductCategories.Select(pc => pc.CategoryId).ToArray() ?? Array.Empty<int>();
            int[] checkedSizeIds = product?.SizeProducts.Select(sp => sp.SizeId).ToArray() ?? Array.Empty<int>();
            int[] checkedColorIds = product?.ColorProducts.Select(cp => cp.ColorId).ToArray() ?? Array.Empty<int>();
            int[] checkedTagIds = product?.TagProducts.Select(tp => tp.TagId).ToArray() ?? Array.Empty<int>();
            
            var images = product?.Images.Select(i => (i.Id, i.Path, i.IsPrimary)).ToArray() ?? Array.Empty<(int, string, bool)>();
            
            return new ProductFormData
            {
                Id = product?.Id,
                Name = product?.Name ?? string.Empty,
                Description = product?.Description ?? string.Empty,
                Price = product?.Price ?? 0,
                DiscountPercent = product?.DiscountPercent ?? 0,
                VatPercent = product?.VatPercent ?? 21,
                StockedAmount = product?.StockedAmount ?? 0,
                Sku = product?.Sku ?? string.Empty,
                VendorId = product?.VendorId,
                Vendors = vendors,
                Categories = categories,
                Sizes = sizes,
                Colors = colors,
                Tags = tags,
                CheckedCategoryIds = checkedCategoryIds,
                CheckedSizeIds = checkedSizeIds,
                CheckedColorIds = checkedColorIds,
                CheckedTagIds = checkedTagIds,
                Images = images
            };
        }
    }

    public class ProductFormData
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal VatPercent { get; set; }
        public int StockedAmount { get; set; }
        public string Sku { get; set; } = string.Empty;
        public int? VendorId { get; set; }
        public List<Vendor> Vendors { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Size> Sizes { get; set; } = new();
        public List<Color> Colors { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();
        public int[] CheckedCategoryIds { get; set; } = Array.Empty<int>();
        public int[] CheckedSizeIds { get; set; } = Array.Empty<int>();
        public int[] CheckedColorIds { get; set; } = Array.Empty<int>();
        public int[] CheckedTagIds { get; set; } = Array.Empty<int>();
        public (int Id, string Path, bool IsPrimary)[] Images { get; set; } = Array.Empty<(int, string, bool)>();
    }
}
