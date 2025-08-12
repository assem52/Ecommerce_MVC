
using Ecommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Data;

public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // apply single config
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());


        modelBuilder.Entity<Category>().HasData(
           new Category { Id = 1, Name = "Electronics", Description = "Devices and gadgets" },
           new Category { Id = 2, Name = "Books", Description = "Literature and educational materials" },
           new Category { Id = 3, Name = "Clothing", Description = "Apparel and accessories" },
           new Category { Id = 4, Name = "Home Appliances", Description = "Appliances for home use" },
           new Category { Id = 5, Name = "Sports", Description = "Sports equipment and apparel" }
       );
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1,imagePath = "/images/macbookm4.jpeg", Name = "MacBook M4 512GB", Price = 1200, CategoryId = 1 },
            new Product { Id = 11,imagePath = "/images/asustuf.jpeg", Name = "ASUS TUF Gaming Laptop", Price = 1500, CategoryId = 1 },
            new Product { Id = 2,imagePath = "/images/iphone16promax.jpeg", Name = "Iphone 16 Pro Max 256GB", Price = 800, CategoryId = 1 },
            new Product { Id = 12,imagePath = "/images/s25ultra.jpeg", Name = "Samsung S25 Ultra 512Gb", Price = 700, CategoryId = 1 },
            new Product { Id = 3,imagePath = "/images/theAlchemist.jpeg", Name = "The ALCHEMIST", Price = 20, CategoryId = 2 },
            new Product { Id = 4,imagePath = "/images/harrypotter.jpeg", Name = "Harry Potter", Price = 15, CategoryId = 2 },
            new Product { Id = 5,imagePath = "/images/hoodie.jpeg", Name = "Hoodie", Price = 30, CategoryId = 3 },
            new Product { Id = 6,imagePath = "/images/tshirt.jpeg", Name = "T-Shirt", Price = 20, CategoryId = 3 },
            new Product { Id = 7,imagePath = "/images/airfryer.jpeg", Name = "Air Fryer", Price = 100, CategoryId = 4 },
            new Product { Id = 8,imagePath = "/images/vacuumcleaner.jpeg", Name = "Vacuum Cleaner", Price = 150, CategoryId = 4 },
            new Product { Id = 9,imagePath = "/images/sportoutfit.jpeg", Name = "Sporting Outfit", Price = 25, CategoryId = 5 },
            new Product { Id = 10,imagePath = "/images/runningshoes.jpeg", Name = "Running Shoes", Price = 60, CategoryId = 5 }
        );
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Assem", UserName = "admin", Password = "123" }
        );

    }
}
