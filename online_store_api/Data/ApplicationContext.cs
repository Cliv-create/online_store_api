using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using online_store_api.Models;

namespace online_store_api.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Product> Products { get; set; }
    }
}
