using Microsoft.EntityFrameworkCore;
using Myschool.Models;
using System.Collections.Generic;
using System.Data.Entity;
using DbContext = System.Data.Entity.DbContext;

namespace Myschool.Data
{
    public class ApplicatioDbContext
    {
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }

            public DbSet<UserModel> Users { get; set; }
        }
    }
}
