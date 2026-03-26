using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CategoryDBContext : DbContext
    {
        public static string ConnectionString { get; set; } =
            "Server=.;Database=InformationApp;Integrated Security=true;TrustServerCertificate=true;";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(ConnectionString);
        }

        public DbSet<News> News { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
