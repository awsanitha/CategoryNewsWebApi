// ASP.NET Core 8.0 minimal hosting model
// Migrated from:
//   - Global.asax / Global.asax.cs  (WebApiApplication : HttpApplication → Application_Start)
//   - App_Start/WebApiConfig.cs     (config.MapHttpAttributeRoutes + config.Routes.MapHttpRoute)
//   - Startup.cs                    (ConfigureServices / Configure)

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Service registrations
// Replaces: GlobalConfiguration.Configure(WebApiConfig.Register)
//           services.AddControllers() from Startup.ConfigureServices
// Newtonsoft.Json is used in place of the default System.Text.Json serializer
// to maintain behavioural parity with the legacy WebAPI project.
// ---------------------------------------------------------------------------
builder.Services.AddControllers()
                .AddNewtonsoftJson();

// Enables the API explorer used by tools such as Swagger/OpenAPI.
builder.Services.AddEndpointsApiExplorer();

// ---------------------------------------------------------------------------
// Connection string is read automatically from appsettings.json.
// Legacy Web.config entry:
//   <add name="CategoryDB"
//        connectionString="data source=.; initial catalog=InformationApp;
//                          integrated security=true;"
//        providerName="System.Data.SqlClient" />
// Usage in application code:
//   builder.Configuration.GetConnectionString("CategoryDB")
// ---------------------------------------------------------------------------

var app = builder.Build();

// ---------------------------------------------------------------------------
// Middleware pipeline
// Replaces: Startup.Configure(IApplicationBuilder app, IWebHostEnvironment env)
// ---------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Replaces the IIS/system.webServer HTTPS handler configuration in Web.config.
app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

// ---------------------------------------------------------------------------
// Route registration
// Replaces: config.MapHttpAttributeRoutes()  → attribute routes on controllers
//           config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{id}", ...)
//
// All controllers in this project use explicit [Route("api/...")] attributes
// (CategoryController, NewsController), so app.MapControllers() resolves every
// route via attribute routing, exactly mirroring config.MapHttpAttributeRoutes().
//
// The conventional fallback below mirrors the legacy DefaultApi route:
//   routeTemplate = "api/{controller}/{id}"  (id optional)
// and handles any controller action that does not carry an explicit [Route].
// ---------------------------------------------------------------------------
app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "api/{controller}/{id?}");

app.Run();
