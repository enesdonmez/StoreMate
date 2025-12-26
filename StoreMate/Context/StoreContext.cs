using Microsoft.EntityFrameworkCore;
using StoreMate.Entities;

namespace StoreMate.Context
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options) { }
       
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasIndex(p => p.ProductId);
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryId);
            modelBuilder.Entity<Customer>().HasIndex(cu => cu.CustomerId);

            modelBuilder.Entity<Customer>().Property(c => c.CustomerBalance).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Product>().Property(p => p.ProductPrice).HasColumnType("decimal(18,2)");

        }
    }
}
