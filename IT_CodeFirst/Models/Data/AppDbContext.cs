using IT_CodeFirst.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IT_CodeFirst.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        protected AppDbContext()
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
    }
}
