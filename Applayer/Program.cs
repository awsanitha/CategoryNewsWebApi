var builder = WebApplication.CreateBuilder(args);

// Add controller services
builder.Services.AddControllers();

var app = builder.Build();

// Route requests to controllers
app.MapControllers();

app.Run();
