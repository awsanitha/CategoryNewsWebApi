using DAL;

var builder = WebApplication.CreateBuilder(args);

// Set the connection string for static EF Core DbContext (preserves existing static repo pattern)
DbConfig.ConnectionString = builder.Configuration.GetConnectionString("CategoryDB") ?? string.Empty;

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
