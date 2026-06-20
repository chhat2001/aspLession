using InventoryManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Electronics", Description = "Electronic gadgets and devices" },
                new Category { CategoryId = 2, Name = "Apparel", Description = "Clothing and fashion accessories" },
                new Category { CategoryId = 3, Name = "Home Goods", Description = "Furniture and home decor" }
            );

            // Seed Suppliers
            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { SupplierId = 1, Name = "TechSource", ContactEmail = "contact@techsource.com", PhoneNumber = "555-1234" },
                new Supplier { SupplierId = 2, Name = "FashionHub", ContactEmail = "sales@fashionhub.com", PhoneNumber = "555-5678" }
            );

            // Assume the Year of Creating is 2025 for seed data.
            // The SKU is computed as:
            // [First 3 letters of Category]-[First 3 letters of Brand]-[First 3 letters of Product Name]-[First 3 letters of Supplier]-Year (2025)
            // If Brand is missing, "BRD" is used.
            // (For these seeds, all Categories and Suppliers are available)

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    Name = "Wireless Headphones",
                    Description = "Noise-cancelling over-ear headphones",
                    Price = 99.99m,
                    Quantity = 50,
                    Brand = "SoundMax",
                    DiscountPercentage = 10,
                    SKU = "ELE-SOU-WIR-TEC-2025", // Electronics (ELE) - SoundMax (SOU) - Wireless (WIR) - TechSource (TEC) - 2025
                    IsActive = true,
                    CategoryId = 1, // Electronics
                    SupplierId = 1  // TechSource
                },
                new Product
                {
                    ProductId = 2,
                    Name = "Designer T-Shirt",
                    Description = "100% cotton, trendy design",
                    Price = 29.99m,
                    Quantity = 150,
                    Brand = "FashionCo",
                    DiscountPercentage = 5,
                    SKU = "APP-FAS-DES-FAS-2025", // Apparel (APP) - FashionCo (FAS) - Designer (DES) - FashionHub (FAS) - 2025
                    IsActive = true,
                    CategoryId = 2, // Apparel
                    SupplierId = 2  // FashionHub
                },
                new Product
                {
                    ProductId = 3,
                    Name = "Smart LED TV",
                    Description = "50-inch 4K Ultra HD Smart LED TV",
                    Price = 499.99m,
                    Quantity = 30,
                    Brand = "VisionTech",
                    DiscountPercentage = 15,
                    SKU = "ELE-VIS-SMA-TEC-2025", // Electronics (ELE) - VisionTech (VIS) - Smart (SMA) - TechSource (TEC) - 2025
                    IsActive = true,
                    CategoryId = 1, // Electronics
                    SupplierId = 1  // TechSource
                },
                new Product
                {
                    ProductId = 4,
                    Name = "Modern Sofa",
                    Description = "Comfortable 3-seater sofa",
                    Price = 299.99m,
                    Quantity = 20,
                    Brand = "HomeComfort",
                    DiscountPercentage = 8,
                    SKU = "HOM-HOM-MOD-FAS-2025", // Home Goods (HOM) - HomeComfort (HOM) - Modern (MOD) - FashionHub (FAS) - 2025
                    IsActive = true,
                    CategoryId = 3, // Home Goods
                    SupplierId = 2  // FashionHub
                },
                new Product
                {
                    ProductId = 5,
                    Name = "Bluetooth Speaker",
                    Description = "Portable wireless speaker with deep bass",
                    Price = 49.99m,
                    Quantity = 80,
                    Brand = "SoundMax",
                    DiscountPercentage = 12,
                    SKU = "ELE-SOU-BLU-TEC-2025", // Electronics (ELE) - SoundMax (SOU) - Bluetooth (BLU) - TechSource (TEC) - 2025
                    IsActive = true,
                    CategoryId = 1, // Electronics
                    SupplierId = 1  // TechSource
                },
                new Product
                {
                    ProductId = 6,
                    Name = "Casual Sneakers",
                    Description = "Comfortable and stylish sneakers",
                    Price = 59.99m,
                    Quantity = 100,
                    // Brand is missing (empty), so default value "BRD" is used in the SKU.
                    Brand = "",
                    DiscountPercentage = 0,
                    SKU = "APP-BRD-CAS-FAS-2025", // Apparel (APP) - Missing Brand => (BRD) - Casual (CAS) - FashionHub (FAS) - 2025
                    IsActive = true,
                    CategoryId = 2, // Apparel
                    SupplierId = 2  // FashionHub
                }
            );  

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, Name = "Alice", Email = "alice@example.com" },
                new Customer { CustomerId = 2, Name = "Bob", Email = "bob@example.com" }
            );
            // SEED PRODUCTS (with Category property assumed to be added)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Laptop", Price = 1200m, StockQuantity = 10, Category = "Electronics" },
                new Product { ProductId = 2, Name = "Phone", Price = 800m, StockQuantity = 15, Category = "Electronics" },
                new Product { ProductId = 3, Name = "Headphones", Price = 100m, StockQuantity = 30, Category = "Accessories" }
            );
            // SEED 18 ORDERS with OrderNumber and various statuses/dates
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderNumber = "ORD-0001", CustomerId = 1, OrderDate = DateTime.Today.AddDays(-1), TotalAmount = 1300m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 2, OrderNumber = "ORD-0002", CustomerId = 2, OrderDate = DateTime.Today.AddDays(-1), TotalAmount = 2200m, OrderStatus = OrderStatus.Pending },
                new Order { OrderId = 3, OrderNumber = "ORD-0003", CustomerId = 1, OrderDate = DateTime.Today.AddDays(-3), TotalAmount = 500m, OrderStatus = OrderStatus.Cancelled },
                new Order { OrderId = 4, OrderNumber = "ORD-0004", CustomerId = 2, OrderDate = DateTime.Today.AddDays(-3), TotalAmount = 1600m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 5, OrderNumber = "ORD-0005", CustomerId = 1, OrderDate = DateTime.Today.AddDays(-3), TotalAmount = 900m, OrderStatus = OrderStatus.Pending },
                new Order { OrderId = 6, OrderNumber = "ORD-0006", CustomerId = 2, OrderDate = DateTime.Today.AddDays(-4), TotalAmount = 1800m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 7, OrderNumber = "ORD-0007", CustomerId = 1, OrderDate = DateTime.Today.AddDays(-5), TotalAmount = 1100m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 8, OrderNumber = "ORD-0008", CustomerId = 2, OrderDate = DateTime.Today.AddDays(-5), TotalAmount = 2500m, OrderStatus = OrderStatus.Cancelled },
                new Order { OrderId = 9, OrderNumber = "ORD-0009", CustomerId = 1, OrderDate = DateTime.Today.AddDays(-5), TotalAmount = 1700m, OrderStatus = OrderStatus.Pending },
                new Order { OrderId = 10, OrderNumber = "ORD-0010", CustomerId = 2, OrderDate = DateTime.Today.AddDays(-5), TotalAmount = 1400m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 11, OrderNumber = "ORD-0011", CustomerId = 1, OrderDate = DateTime.Today.AddDays(-25), TotalAmount = 2000m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 12, OrderNumber = "ORD-0012", CustomerId = 2, OrderDate = DateTime.Today.AddDays(-25), TotalAmount = 2100m, OrderStatus = OrderStatus.Pending },
                new Order { OrderId = 13, OrderNumber = "ORD-0013", CustomerId = 1, OrderDate = DateTime.Today.AddDays(-25), TotalAmount = 1300m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 14, OrderNumber = "ORD-0014", CustomerId = 2, OrderDate = DateTime.Today.AddDays(-35), TotalAmount = 1900m, OrderStatus = OrderStatus.Cancelled },
                new Order { OrderId = 15, OrderNumber = "ORD-0015", CustomerId = 1, OrderDate = DateTime.Today.AddDays(-35), TotalAmount = 1500m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 16, OrderNumber = "ORD-0016", CustomerId = 1, OrderDate = DateTime.Today, TotalAmount = 300m, OrderStatus = OrderStatus.Pending },
                new Order { OrderId = 17, OrderNumber = "ORD-0017", CustomerId = 2, OrderDate = DateTime.Today, TotalAmount = 800m, OrderStatus = OrderStatus.Completed },
                new Order { OrderId = 18, OrderNumber = "ORD-0018", CustomerId = 1, OrderDate = DateTime.Today, TotalAmount = 150m, OrderStatus = OrderStatus.Cancelled }
            );
            // SEED ORDER ITEMS
            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem { OrderItemId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 1200m },
                new OrderItem { OrderItemId = 2, OrderId = 1, ProductId = 3, Quantity = 1, UnitPrice = 100m },
                new OrderItem { OrderItemId = 3, OrderId = 2, ProductId = 1, Quantity = 1, UnitPrice = 1200m },
                new OrderItem { OrderItemId = 4, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 1000m },
                new OrderItem { OrderItemId = 5, OrderId = 3, ProductId = 3, Quantity = 5, UnitPrice = 100m },
                new OrderItem { OrderItemId = 6, OrderId = 4, ProductId = 2, Quantity = 2, UnitPrice = 800m },
                new OrderItem { OrderItemId = 7, OrderId = 5, ProductId = 3, Quantity = 3, UnitPrice = 300m },
                new OrderItem { OrderItemId = 8, OrderId = 6, ProductId = 1, Quantity = 1, UnitPrice = 1200m },
                new OrderItem { OrderItemId = 9, OrderId = 6, ProductId = 3, Quantity = 1, UnitPrice = 600m },
                new OrderItem { OrderItemId = 10, OrderId = 7, ProductId = 2, Quantity = 1, UnitPrice = 1100m },
                new OrderItem { OrderItemId = 11, OrderId = 8, ProductId = 1, Quantity = 1, UnitPrice = 2500m },
                new OrderItem { OrderItemId = 12, OrderId = 9, ProductId = 3, Quantity = 2, UnitPrice = 850m },
                new OrderItem { OrderItemId = 13, OrderId = 10, ProductId = 2, Quantity = 1, UnitPrice = 1400m },
                new OrderItem { OrderItemId = 14, OrderId = 11, ProductId = 1, Quantity = 1, UnitPrice = 2000m },
                new OrderItem { OrderItemId = 15, OrderId = 12, ProductId = 2, Quantity = 1, UnitPrice = 2100m },
                new OrderItem { OrderItemId = 16, OrderId = 13, ProductId = 3, Quantity = 1, UnitPrice = 1300m },
                new OrderItem { OrderItemId = 17, OrderId = 14, ProductId = 1, Quantity = 1, UnitPrice = 1900m },
                new OrderItem { OrderItemId = 18, OrderId = 15, ProductId = 2, Quantity = 1, UnitPrice = 1500m },
                new OrderItem { OrderItemId = 19, OrderId = 16, ProductId = 3, Quantity = 3, UnitPrice = 100m },
                new OrderItem { OrderItemId = 20, OrderId = 17, ProductId = 2, Quantity = 1, UnitPrice = 800m },
                new OrderItem { OrderItemId = 21, OrderId = 18, ProductId = 3, Quantity = 1, UnitPrice = 150m }
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
      
    }
}