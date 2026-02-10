using ApiAngularProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAngularProject.Data
{
    public class StoreContext :DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options) { }
        public DbSet<Donor> Donors => Set<Donor>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Gift> Gifts => Set<Gift>();
        public DbSet<Category> Categories => Set<Category>();

        public DbSet<Purchase> Purchases => Set<Purchase>();

        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // כאן אנחנו מגדירים את הקשר בין Purchase ל-User בלי Cascade Delete
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.User)
                .WithMany(u => u.Purchases) // אם ב-User יש Collection<Purchase>
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict); // מונע מחיקות אוטומטיות

            // אפשר להוסיף עוד הגדרות אם צריך עבור Gifts, Cart וכו'
        }

    }
}
