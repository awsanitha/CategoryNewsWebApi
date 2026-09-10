using DAL;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Configure DB connection string for the static repository pattern used by DAL/BLL.
// In dev the default value from CategoryDBContext is used; override via appsettings.json
// or environment variable "ConnectionStrings__CategoryDB" in test/prod environments.
var connectionString = builder.Configuration.GetConnectionString("CategoryDB");
if (!string.IsNullOrEmpty(connectionString))
{
    CategoryDBContext.ConnectionString = connectionString;
}

// Add ASP.NET Core services
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();

app.MapControllers();

app.Run();
