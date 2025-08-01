using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using shoppingweb.Models;
using System.Linq;

namespace shoppingweb.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<PointTransaction> PointTransactions { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<UserCoupon> UserCoupons { get; set; }
        public DbSet<UserPhoto> UserPhotos { get; set; }
        // 可依需求擴充其他 DbSet

        public static void SeedTestData(ApplicationDbContext context)
        {
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "3C" },
                    new Category { Name = "服飾" },
                    new Category { Name = "食品" }
                );
                context.SaveChanges();
            }
            if (!context.Products.Any())
            {
                var cat = context.Categories.First();
                context.Products.AddRange(
                    new Product { Name = "手機", Description = "高階智慧型手機", Price = 20000, Stock = 10, CategoryId = cat.Id },
                    new Product { Name = "筆電", Description = "輕薄筆記型電腦", Price = 35000, Stock = 5, CategoryId = cat.Id }
                );
                context.SaveChanges();
            }
            // 可依需求擴充更多測試資料
        }
    }
} 