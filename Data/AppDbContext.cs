using Microsoft.EntityFrameworkCore;
using nyatproje.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace nyatproje.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // USERS
        public DbSet<User> Users { get; set; }

        // PRODUCTS
        public DbSet<Product> Products { get; set; }
        public DbSet<SimpleProduct> SimpleProducts { get; set; }
        public DbSet<CompositeProduct> CompositeProducts { get; set; }

        // CART
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        // ORDER
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        // SHIPMENT
        public DbSet<Shipment> Shipments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasDiscriminator<string>("ProductType")
                .HasValue<SimpleProduct>("Simple")
                .HasValue<CompositeProduct>("Composite");

           
       
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>(); 
            modelBuilder.Entity<User>()
          .Property(u => u.Id)
          .ValueGeneratedOnAdd();
        }


    }
}