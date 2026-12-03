using BookStore.RepositoryLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.RepositoryLayer.Context
{
    public class BookStoreDbContext : DbContext
    {
        public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options) : base(options)
        {
        }

        public DbSet<UserEntity> Users => Set<UserEntity>();
        public DbSet<AddressEntity> Addresses => Set<AddressEntity>();
        public DbSet<BookEntity> Books => Set<BookEntity>();
        public DbSet<CartEntity> Carts => Set<CartEntity>();
        public DbSet<WishlistEntity> Wishlists => Set<WishlistEntity>();
        public DbSet<OrderEntity> Orders => Set<OrderEntity>();
        public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();
        public DbSet<FeedbackEntity> Feedbacks => Set<FeedbackEntity>();
        public DbSet<NotifyMeEntity> NotifyMes => Set<NotifyMeEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- User ----------
            modelBuilder.Entity<UserEntity>(e =>
            {
                e.ToTable("Users");
                e.HasIndex(u => u.Email).IsUnique();
            });

            // ---------- Address ----------
            modelBuilder.Entity<AddressEntity>(e =>
            {
                e.ToTable("Addresses");
                e.HasOne(a => a.User)
                 .WithMany(u => u.Addresses)
                 .HasForeignKey(a => a.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Book ----------
            modelBuilder.Entity<BookEntity>(e =>
            {
                e.ToTable("Books");
                e.HasIndex(b => b.Title);
                // Seeded rows use ids 1-5 explicitly; Postgres doesn't advance the identity
                // sequence for explicit ids, so start it past the seed range to avoid collisions.
                e.Property(b => b.BookId).HasIdentityOptions(startValue: 100);
            });

            // ---------- Cart: one row per user + book ----------
            modelBuilder.Entity<CartEntity>(e =>
            {
                e.ToTable("Carts");
                e.HasIndex(c => new { c.UserId, c.BookId }).IsUnique();
                e.HasOne(c => c.User)
                 .WithMany(u => u.CartItems)
                 .HasForeignKey(c => c.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(c => c.Book)
                 .WithMany()
                 .HasForeignKey(c => c.BookId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Wishlist: one row per user + book ----------
            modelBuilder.Entity<WishlistEntity>(e =>
            {
                e.ToTable("Wishlists");
                e.HasIndex(w => new { w.UserId, w.BookId }).IsUnique();
                e.HasOne(w => w.User)
                 .WithMany(u => u.WishlistItems)
                 .HasForeignKey(w => w.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(w => w.Book)
                 .WithMany()
                 .HasForeignKey(w => w.BookId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- Order ----------
            // Restrict: deleting a user or an address must never wipe order history.
            modelBuilder.Entity<OrderEntity>(e =>
            {
                e.ToTable("Orders");
                e.HasOne(o => o.User)
                 .WithMany(u => u.Orders)
                 .HasForeignKey(o => o.UserId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(o => o.Address)
                 .WithMany()
                 .HasForeignKey(o => o.AddressId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- OrderItem ----------
            modelBuilder.Entity<OrderItemEntity>(e =>
            {
                e.ToTable("OrderItems");
                e.HasOne(i => i.Order)
                 .WithMany(o => o.OrderItems)
                 .HasForeignKey(i => i.OrderId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(i => i.Book)
                 .WithMany()
                 .HasForeignKey(i => i.BookId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- Feedback: one review per user per book ----------
            modelBuilder.Entity<FeedbackEntity>(e =>
            {
                e.ToTable("Feedbacks");
                e.HasIndex(f => new { f.UserId, f.BookId }).IsUnique();
                e.HasOne(f => f.User)
                 .WithMany(u => u.Feedbacks)
                 .HasForeignKey(f => f.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(f => f.Book)
                 .WithMany(b => b.Feedbacks)
                 .HasForeignKey(f => f.BookId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ---------- NotifyMe: one request per user + book ----------
            modelBuilder.Entity<NotifyMeEntity>(e =>
            {
                e.ToTable("NotifyMes");
                e.HasIndex(n => new { n.UserId, n.BookId }).IsUnique();
                e.HasOne(n => n.User)
                 .WithMany()
                 .HasForeignKey(n => n.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(n => n.Book)
                 .WithMany()
                 .HasForeignKey(n => n.BookId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            SeedBooks(modelBuilder);
        }

        // Books from the XD design, so the Book module can be tested before an admin API exists.
        // Dates are fixed (not DateTime.UtcNow) so every migration sees the same seed data.
        private static void SeedBooks(ModelBuilder modelBuilder)
        {
            var seededAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<BookEntity>().HasData(
                new BookEntity { BookId = 1, Title = "Don't Make Me Think", Author = "Steve Krug", Description = "A common sense approach to web usability.", Price = 2000m, DiscountPrice = 1500m, Quantity = 20, CreatedAt = seededAt, UpdatedAt = seededAt },
                new BookEntity { BookId = 2, Title = "React Material-UI", Author = "Cookbook", Description = "Recipes for building React UIs with Material-UI.", Price = 1000m, DiscountPrice = 780m, Quantity = 15, CreatedAt = seededAt, UpdatedAt = seededAt },
                new BookEntity { BookId = 3, Title = "UX For Dummies", Author = "Kevin P. Nichols", Description = "A beginner's guide to user experience design.", Price = 2000m, DiscountPrice = 1500m, Quantity = 0, CreatedAt = seededAt, UpdatedAt = seededAt },
                new BookEntity { BookId = 4, Title = "Lean UX", Author = "Jeff Gothelf", Description = "Applying lean principles to improve user experience.", Price = 1800m, DiscountPrice = 1350m, Quantity = 10, CreatedAt = seededAt, UpdatedAt = seededAt },
                new BookEntity { BookId = 5, Title = "The Design of Everyday Things", Author = "Don Norman", Description = "Why some products satisfy customers while others frustrate them.", Price = 1600m, DiscountPrice = 1200m, Quantity = 8, CreatedAt = seededAt, UpdatedAt = seededAt }
            );
        }
    }
}
