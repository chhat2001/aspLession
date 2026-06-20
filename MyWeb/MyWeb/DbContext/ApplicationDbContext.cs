using Microsoft.EntityFrameworkCore;
using MyWeb.Models;

namespace MyWeb.AppDbContext
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Example DbSet for a Users table
        public DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Add custom configurations here if needed
            // modelBuilder.Entity<User>().ToTable("Users");
        }
    }
}