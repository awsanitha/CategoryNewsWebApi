using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CategoryDBContext : DbContext
    {
        public CategoryDBContext() { }

        public CategoryDBContext(DbContextOptions<CategoryDBContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(DbConfig.ConnectionString);
            }
        }

        public DbSet<News> News { get; set; }

        public DbSet<Category> Categories { get; set; }
    }
}
