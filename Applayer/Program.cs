var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

DAL.CategoryDBContext.ConnectionString =
    builder.Configuration.GetConnectionString("CategoryDB")
    ?? DAL.CategoryDBContext.ConnectionString;

app.MapControllers();

app.Run();
