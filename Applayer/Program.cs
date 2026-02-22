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

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
