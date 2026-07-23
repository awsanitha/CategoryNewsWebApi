using DAL;

var builder = WebApplication.CreateBuilder(args);

// Configure EF6 connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("CategoryDB");
if (!string.IsNullOrEmpty(connectionString))
{
    CategoryDBContext.ConnectionString = connectionString;
}

builder.Services.AddControllers();

var app = builder.Build();

app.UseRouting();
app.MapControllers();

app.Run();
