using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CategoryDBContext : DbContext
    {
        /// <summary>
        /// Connection string used by the static repository pattern.
        /// Set this from your application startup (e.g. Program.cs) before
        /// any repository method is called.  Defaults to the local dev database.
        /// Override via appsettings.json "ConnectionStrings:CategoryDB" or the
        /// environment variable "ConnectionStrings__CategoryDB" in test/prod.
        /// </summary>
        public static string ConnectionString { get; set; } =
            "Server=.;Database=InformationApp;Integrated Security=true;TrustServerCertificate=true";

        // EF Core: configure via OnConfiguring so the static repo pattern continues
        // to work without requiring explicit DbContextOptions injection.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        public DbSet<News> News { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;
    }
}
