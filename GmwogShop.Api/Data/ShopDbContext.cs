using Microsoft.EntityFrameworkCore;

namespace GmwogShop.Api.Data
{
    public class ShopDbContext : DbContext
    {
        public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
        {
        }

        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<GoodsCategory> GoodsCategories { get; set; }
        public DbSet<Good> Goods { get; set; }
        public DbSet<PvzPoint> PvzPoints { get; set; }
        public DbSet<ShippingType> ShippingTypes { get; set; }
        public DbSet<OrderState> OrderStates { get; set; }
        public DbSet<CustomerOrder> CustomerOrders { get; set; }
        public DbSet<OrderPosition> OrderPositions { get; set; }
        public DbSet<BasketItem> BasketItems { get; set; }
        public DbSet<WishItem> WishItems { get; set; }
        public DbSet<GoodsReview> GoodsReviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Good>()
                .Property(g => g.Price)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<CustomerOrder>()
                .Property(o => o.TotalSum)
                .HasColumnType("decimal(12,2)");

            modelBuilder.Entity<OrderPosition>()
                .Property(p => p.PriceAtOrder)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<BasketItem>()
                .HasIndex(b => new { b.AccountId, b.GoodId })
                .IsUnique();

            modelBuilder.Entity<WishItem>()
                .HasIndex(w => new { w.AccountId, w.GoodId })
                .IsUnique();

            modelBuilder.Entity<Account>()
                .HasIndex(a => a.Login)
                .IsUnique();
        }
    }
}
