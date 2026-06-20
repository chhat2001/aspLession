using Microsoft.EntityFrameworkCore;
using createTable.Models;

namespace createTable.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }
    
    public DbSet<UserModel> Users { get; set; }
}