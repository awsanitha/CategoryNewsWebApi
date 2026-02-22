using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CategoryDBContext : DbContext
    {
        public CategoryDBContext(DbContextOptions<CategoryDBContext> options) : base(options) { }

        public DbSet<News> News { get; set; }

        public DbSet<Category> Categories { get; set; }
    }
}
