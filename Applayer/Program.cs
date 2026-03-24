using DAL;
using DAL.Repos;
using BLL.Service;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CategoryDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CategoryDB")));

builder.Services.AddScoped<CategoryRepo>();
builder.Services.AddScoped<NewsRepo>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<NewsService>();

builder.Services.AddControllers()
    .AddNewtonsoftJson();

var app = builder.Build();

app.MapControllers();

app.Run();
