namespace DAL
{
    /// <summary>
    /// Holds the database connection string, set during application startup.
    /// </summary>
    public static class DbConfig
    {
        public static string ConnectionString { get; set; } = string.Empty;
    }
}
