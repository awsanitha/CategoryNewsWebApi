using BLL.Service;
using DAL;
using DAL.Repos;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("CategoryDB");
builder.Services.AddDbContext<CategoryDBContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<CategoryRepo>();
builder.Services.AddScoped<NewsRepo>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<NewsService>();

var app = builder.Build();

app.MapControllers();

app.Run();
