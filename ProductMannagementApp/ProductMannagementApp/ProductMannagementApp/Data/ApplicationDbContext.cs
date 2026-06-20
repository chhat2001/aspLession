using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProductMannagementApp.Models;

namespace ProductMannagementApp.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // << ចាំបាច់ add នេះ!!

        // Seed data
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, Name = "Electronics" },
            new Category { CategoryId = 2, Name = "Apparel" },
            new Category { CategoryId = 3, Name = "Home Goods" });

        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { SupplierId = 1, Name = "TechSource" },
            new Supplier { SupplierId = 2, Name = "FashionHub" });

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Name = "Wireless Headphones", Brand = "SoundMax", SKU = "ELE-SOU-WIR-2025", Price = 99.99m, Quantity = 50, IsActive = true, CategoryId = 1, SupplierId = 1 },
            new Product { ProductId = 2, Name = "Designer T-Shirt", Brand = "FashionCo", SKU = "APP-FAS-DES-2025", Price = 29.99m, Quantity = 150, IsActive = true, CategoryId = 2, SupplierId = 2 },
            new Product { ProductId = 3, Name = "Smart LED TV", Brand = "VisionTech", SKU = "ELE-VIS-SMA-2025", Price = 499.99m, Quantity = 30, IsActive = true, CategoryId = 1, SupplierId = 1 },
            new Product { ProductId = 4, Name = "Modern Sofa", Brand = "HomeComfort", SKU = "HOM-HOM-MOD-2025", Price = 299.99m, Quantity = 20, IsActive = true, CategoryId = 3, SupplierId = 2 },
            new Product { ProductId = 5, Name = "Bluetooth Speaker", Brand = "SoundMax", SKU = "ELE-SOU-BLU-2025", Price = 49.99m, Quantity = 80, IsActive = true, CategoryId = 1, SupplierId = 1 });
    }
}