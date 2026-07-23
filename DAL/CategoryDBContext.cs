using DAL.Models;
using System.Data.Entity;

namespace DAL
{
    public class CategoryDBContext : DbContext
    {
        /// <summary>
        /// Set this from Program.cs at startup to provide the connection string from appsettings.json.
        /// Falls back to the hardcoded default if not set.
        /// </summary>
        public static string ConnectionString { get; set; } =
            "Server=.;Database=InformationApp;Integrated Security=True;";

        public CategoryDBContext() : base(ConnectionString) { }

        public DbSet<News> News { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;
    }
}
