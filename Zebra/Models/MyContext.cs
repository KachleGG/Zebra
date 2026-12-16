using Microsoft.EntityFrameworkCore;
using Zebra.Models;

namespace Zebra
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("server=mysqlstudenti.litv.sssvt.cz;database=4b1_kachlikmarek_db2;user=kachlikmarek;password=123456");
        }

        public DbSet<Admin> Admins => Set<Admin>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Vendor> Vendors => Set<Vendor>();
        public DbSet<Size> Sizes => Set<Size>();
        public DbSet<Color> Colors => Set<Color>();
        public DbSet<Tag> Tags => Set<Tag>();
        public DbSet<ShippingMethod> ShippingMethods => Set<ShippingMethod>();
        public DbSet<PaymentType> PaymentTypes => Set<PaymentType>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
        public DbSet<SizeProduct> SizeProducts => Set<SizeProduct>();
        public DbSet<ColorProduct> ColorProducts => Set<ColorProduct>();
        public DbSet<TagProduct> TagProducts => Set<TagProduct>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderProduct> OrderProducts => Set<OrderProduct>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure snake_case naming convention for all entities
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.Name != "Id") // Id je výjimka
                    {
                        var snakeCaseName = string.Concat(
                            property.Name.Select((c, i) => i > 0 && char.IsUpper(c) ? "_" + char.ToLower(c) : char.ToLower(c).ToString())
                        );
                        property.SetColumnName(snakeCaseName);
                    }
                }
            }

            // Admins
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.ToTable("admins");
                entity.HasIndex(a => a.Username).IsUnique();
                entity.HasIndex(a => a.Email).IsUnique();
            });

            // Categories, Vendors, Sizes, Colors, Tags (simple name-only tables)
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("categories");
                entity.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<Vendor>(entity =>
            {
                entity.ToTable("vendors");
                entity.HasIndex(v => v.Name).IsUnique();
            });

            modelBuilder.Entity<Size>(entity =>
            {
                entity.ToTable("sizes");
                entity.HasIndex(s => s.Name).IsUnique();
            });

            modelBuilder.Entity<Color>(entity =>
            {
                entity.ToTable("colors");
                entity.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.ToTable("tags");
                entity.HasIndex(t => t.Name).IsUnique();
            });

            // ShippingMethods
            modelBuilder.Entity<ShippingMethod>(entity =>
            {
                entity.ToTable("shipping_methods");
                entity.Property(sm => sm.Price).HasDefaultValue(0m);
            });

            // PaymentTypes
            modelBuilder.Entity<PaymentType>(entity =>
            {
                entity.ToTable("payment_types");
            });

            // Products
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("products");
                entity.Property(p => p.DiscountPercent).HasDefaultValue(0m);
                entity.Property(p => p.VatPercent).HasDefaultValue(21m);
                entity.Property(p => p.StockedAmount).HasDefaultValue(0);
                entity.Property(p => p.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(p => p.Sku).IsUnique();
                entity.HasOne(p => p.Vendor).WithMany(v => v.Products).HasForeignKey(p => p.VendorId).OnDelete(DeleteBehavior.SetNull);
            });

            // ProductImages — tricky: has a generated column `primary_for_product` in the DB
            modelBuilder.Entity<ProductImage>(entity =>
            {
                entity.ToTable("product_images");
                entity.Property(pi => pi.IsPrimary).HasDefaultValue(false);
                entity.Property(pi => pi.SortOrder).HasDefaultValue(0);
                entity.HasOne(pi => pi.Product).WithMany(p => p.Images).HasForeignKey(pi => pi.ProductId).OnDelete(DeleteBehavior.Cascade);
            });

            // ProductCategories, SizeProducts, ColorProducts, TagProducts — explicit Id (not auto-increment)
            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.ToTable("product_categories");
                entity.Property(pc => pc.Id).ValueGeneratedNever();
                entity.HasOne(pc => pc.Product).WithMany(p => p.ProductCategories).HasForeignKey(pc => pc.ProductId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(pc => pc.Category).WithMany(c => c.ProductCategories).HasForeignKey(pc => pc.CategoryId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SizeProduct>(entity =>
            {
                entity.ToTable("sizes_products");
                entity.Property(sp => sp.Id).ValueGeneratedNever();
                entity.HasOne(sp => sp.Product).WithMany(p => p.SizeProducts).HasForeignKey(sp => sp.ProductId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(sp => sp.Size).WithMany(s => s.SizeProducts).HasForeignKey(sp => sp.SizeId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ColorProduct>(entity =>
            {
                entity.ToTable("colors_products");
                entity.Property(cp => cp.Id).ValueGeneratedNever();
                entity.HasOne(cp => cp.Product).WithMany(p => p.ColorProducts).HasForeignKey(cp => cp.ProductId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(cp => cp.Color).WithMany(c => c.ColorProducts).HasForeignKey(cp => cp.ColorId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TagProduct>(entity =>
            {
                entity.ToTable("tags_products");
                entity.Property(tp => tp.Id).ValueGeneratedNever();
                entity.HasOne(tp => tp.Product).WithMany(p => p.TagProducts).HasForeignKey(tp => tp.ProductId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(tp => tp.Tag).WithMany(t => t.TagProducts).HasForeignKey(tp => tp.TagId).OnDelete(DeleteBehavior.Cascade);
            });

            // Reviews
            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable("reviews");
                entity.Property(r => r.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasOne(r => r.Product).WithMany(p => p.Reviews).HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Cascade);
            });

            // Addresses
            modelBuilder.Entity<Address>(entity =>
            {
                entity.ToTable("addresses");
                entity.Property(a => a.AddressLine).HasColumnName("address");
            });

            // Orders
            modelBuilder.Entity<Order>(entity =>
            {
                entity.ToTable("orders");
                entity.Property(o => o.ShippingPrice).HasDefaultValue(0m);
                entity.Property(o => o.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(o => o.Status).HasDefaultValue("new");
                
                entity.HasOne(o => o.ShippingMethod).WithMany(sm => sm.Orders).HasForeignKey(o => o.ShippingMethodId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(o => o.PaymentType).WithMany(pt => pt.Orders).HasForeignKey(o => o.PaymentTypeId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(o => o.ShippingAddress).WithMany().HasForeignKey(o => o.ShippingAddressId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(o => o.BillingAddress).WithMany().HasForeignKey(o => o.BillingAddressId).OnDelete(DeleteBehavior.Restrict);
                
                entity.HasIndex(o => o.CreatedAt);
            });

            // OrderProducts
            modelBuilder.Entity<OrderProduct>(entity =>
            {
                entity.ToTable("orders_products");
                entity.Property(op => op.DiscountPercent).HasDefaultValue(0m);
                entity.HasOne(op => op.Order).WithMany(o => o.OrderProducts).HasForeignKey(op => op.OrderId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(op => op.Product).WithMany().HasForeignKey(op => op.ProductId).OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}