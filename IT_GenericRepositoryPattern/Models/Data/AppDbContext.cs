using IT_GenericRepositoryPattern.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IT_GenericRepositoryPattern.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }

        public DbSet<Category> Categories { get; set; }
    }
}
