using IT_RepositoryPattern.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IT_RepositoryPattern.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public AppDbContext()
        {
            
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
