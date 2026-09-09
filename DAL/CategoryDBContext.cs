using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CategoryDBContext : DbContext
    {
        // Constructor for ASP.NET Core dependency injection
        public CategoryDBContext(DbContextOptions<CategoryDBContext> options) : base(options) { }

        // Parameterless constructor used by the static repository pattern
        public CategoryDBContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Fallback connection string — override via DI / appsettings.json in production
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=InformationApp;Integrated Security=True;TrustServerCertificate=True;");
            }
        }

        public DbSet<News> News { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
