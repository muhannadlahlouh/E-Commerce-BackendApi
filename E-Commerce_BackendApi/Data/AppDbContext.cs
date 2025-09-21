using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using E_Commerce_BackendApi.Data.Models;

namespace E_Commerce_BackendApi.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
           
        }
        public DbSet<Payment> payment {  get; set; }
        public DbSet<Address> addresses { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<OrderItems> ordersItems { get; set; }
        public DbSet<TrackingDetail> trackings { get; set; }
        public DbSet<Cart> cart { get; set; }
        public DbSet<CartProduct> cartProduct { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<Product> products { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            SeedRoles(builder);
        }

        private static void SeedRoles(ModelBuilder bulider)
        {
            bulider.Entity<IdentityRole>().HasData(
                new IdentityRole() { Name="Admin",ConcurrencyStamp="1",NormalizedName="Admin"},
                new IdentityRole() { Name="User",ConcurrencyStamp="2",NormalizedName="User"}
                
                );
        }
    }
}
