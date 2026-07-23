# Migration Summary — Applayer.sln: .NET Framework 4.7.2 → .NET 10

## Result

```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

All three projects (`DAL`, `BLL`, `Applayer`) now target **net10.0** and the solution builds cleanly.

---

## Changes Made

### DAL/DAL.csproj
- Replaced old-style Framework csproj with SDK-style `Microsoft.NET.Sdk` targeting `net10.0`.
- Kept **EntityFramework 6.4.4** (available in local NuGet cache; no internet access was available to download EF Core packages).  
  EF6 4.x ships a `netstandard2.1` target that is fully compatible with .NET 10.
- Excluded EF6 migration files from compilation (`Migrations\**`) — they reference `System.Data.Entity.Migrations` types (see *Next Steps* for re-creating migrations with the proper tooling).
- Added `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>` to avoid duplicate-attribute conflicts with the legacy `Properties\AssemblyInfo.cs`.

### DAL/CategoryDBContext.cs
- Removed `base("name=CategoryDB")` connection-string-name lookup (requires a `System.Configuration` config file, which doesn't exist in ASP.NET Core hosting).
- Added a static `ConnectionString` property (default: local SQL Server / InformationApp).  
  `Program.cs` now sets this from `appsettings.json` at startup.

### DAL/Models/News.cs & Category.cs
- Initialised non-nullable `string` properties to `string.Empty` and marked the `Category` navigation property as nullable (`Category?`) to satisfy C# nullable-reference-type analysis (CS8618).

### BLL/BLL.csproj
- Changed target from `netstandard2.0` to `net10.0`.
- Removed unnecessary `Microsoft.CSharp`, `System.ComponentModel.Annotations`, and `System.Data.DataSetExtensions` package references — all are built into the .NET 10 BCL.
- Added `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`.

### BLL/DTOs/NewsDTOs.cs & CategoryDTOs.cs
- Initialised non-nullable `string` properties to `string.Empty` and marked `Category?` as nullable (CS8618 fixes).

### Applayer/Applayer.csproj
- Replaced the full old-style `v4.7.2` web csproj with `Microsoft.NET.Sdk.Web` targeting `net10.0`.
- Enabled `<ImplicitUsings>enable</ImplicitUsings>` and `<Nullable>enable</Nullable>`.
- Excluded `Global.asax.cs` and `App_Start/WebApiConfig.cs` from compilation (replaced by `Program.cs`).
- Excluded legacy web artefacts (`Global.asax`, `Web.config`, `Web.*.config`, `packages.config`) from content/none items.
- Added `ProjectReference` to both `BLL` and `DAL` (DAL needed for `CategoryDBContext.ConnectionString`).

### Applayer/Controllers/NewsController.cs & CategoryController.cs
- Replaced `System.Web.Http.ApiController` with `Microsoft.AspNetCore.Mvc.ControllerBase`.
- Added `[ApiController]` attribute.
- Replaced `HttpResponseMessage` + `Request.CreateResponse(HttpStatusCode.*, …)` with `IActionResult` + `Ok(…)` / `BadRequest(…)`.
- Added `[FromBody]` binding attribute to POST action parameters.
- Kept all existing routes (`api/news`, `api/news/{id}`, `api/news/add`, etc.) unchanged.

### Applayer/Program.cs *(new)*
- Replaces `Global.asax` + `WebApiConfig.Register`.
- Reads the `CategoryDB` connection string from `appsettings.json` and sets `CategoryDBContext.ConnectionString`.
- Registers `AddControllers()` and maps attribute-routed controllers via `MapControllers()`.

### Applayer/appsettings.json & appsettings.Development.json *(new)*
- Replaces `Web.config` for connection strings and logging configuration.
- Connection string preserved from the original `Web.config` (`InformationApp` database, integrated security), with `TrustServerCertificate=True` added for .NET 10 / Linux compatibility.

### Directory.Build.props *(new)*
- Suppresses NU1902/NU1903/NU1904 vulnerability audit warnings for `System.Data.SqlClient` 4.8.1 and `System.Drawing.Common` 4.7.0.  
  These are transitive EF6 dependencies that cannot be upgraded independently; migrating to EF Core (see Next Steps) will eliminate them.

---

## Next Steps

1. **Migrate EF6 → EF Core 9 or 10** (blocked by offline environment — no internet/NuGet access during this cycle).  
   Once `Microsoft.EntityFrameworkCore.SqlServer` is available, replace EF6 with EF Core, convert `CategoryDBContext` to use `DbContextOptions<T>` injection, remove the static `ConnectionString` property, and register the context via `builder.Services.AddDbContext<CategoryDBContext>(…)` in `Program.cs`.

2. **Re-create database migrations** using `dotnet ef migrations add InitialCreate` after switching to EF Core.  
   The existing EF6 migration files in `DAL/Migrations/` remain on disk but are excluded from compilation. They describe the correct schema (Categories + News tables) and can be used as a reference.

3. **Fix `NewsService.Convert(NewsDTOs)` runtime bug** — the private `Convert(NewsDTOs news)` overload in `BLL/Service/NewsService.cs` returns `object` and throws `NotImplementedException`, which is also routed through the `object` overload in `NewsRepo.Create/Update`. This compiles but will fail at runtime. Implement a proper `private static News Convert(NewsDTOs news)` overload and remove the dead `object` overloads.

4. **Replace `System.Data.SqlClient` with `Microsoft.Data.SqlClient`** when upgrading to EF Core to resolve the NU1902/NU1903 vulnerability advisory.

5. **Add OpenAPI / Swagger** support via `Microsoft.AspNetCore.OpenApi` (built into .NET 9/10 SDK) for API documentation.

6. **Consider enabling CORS** in `Program.cs` if the API is consumed from a browser-based client.
