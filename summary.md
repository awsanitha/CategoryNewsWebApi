# Migration Summary — .NET Framework 4.7.2 → net10.0

## Build result
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

All five targets compile cleanly:
- `DAL` → `net10.0` + `netstandard2.0`
- `BLL` → `net10.0` + `netstandard2.0`
- `Applayer` → `net10.0`

---

## Changes made

### Applayer — full SDK-style web project

| File | Action |
|------|--------|
| `Applayer.csproj` | Replaced old-style (ToolsVersion 15) csproj with `Microsoft.NET.Sdk.Web`, targeting `net10.0`. Removed all legacy package references (`Microsoft.AspNet.WebApi.*`, `EntityFramework`, `Newtonsoft.Json` via HintPath), old MSBuild imports, and IIS-specific property groups. Excluded `Global.asax.cs`, `App_Start\WebApiConfig.cs`, `Properties\AssemblyInfo.cs`, and legacy `Web.config` transforms from compilation. |
| `Program.cs` *(new)* | Replaces `Global.asax` + `WebApiConfig.cs`. Sets up `AddControllers()`, `MapControllers()`, and reads the `CategoryDB` connection string from configuration to initialise `DAL.CategoryDBContext.ConnectionString`. |
| `appsettings.json` *(new)* | Replaces `Web.config`. Holds the `CategoryDB` SQL Server connection string (dev default: local instance, `InformationApp` database). |
| `appsettings.Development.json` *(new)* | Development-environment logging overrides. |
| `Controllers/NewsController.cs` | Migrated from `ApiController` + `HttpResponseMessage` (Web API 2 / `System.Web.Http`) to `ControllerBase` + `IActionResult` (ASP.NET Core MVC). Added `[ApiController]` and `[FromBody]` on POST parameter. |
| `Controllers/CategoryController.cs` | Same migration as `NewsController`. |

### DAL — multi-targeted library

| File | Action |
|------|--------|
| `DAL.csproj` | Changed to `<TargetFrameworks>net10.0;netstandard2.0</TargetFrameworks>`. On `net10.0`: adds `Microsoft.EntityFrameworkCore` 9.0.0 + `Microsoft.EntityFrameworkCore.SqlServer` 9.0.0; excludes EF6 migration files. On `netstandard2.0`: exposes only Model types (Category, News); excludes `CategoryDBContext.cs`, `Repos/**`, `Migrations/**` (EF6 4.4.4 has no `netstandard2.0` assets). |
| `CategoryDBContext.cs` | Migrated from EF6 (`System.Data.Entity.DbContext`, `base("name=CategoryDB")`) to EF Core (`Microsoft.EntityFrameworkCore.DbContext`, `OnConfiguring` with static `ConnectionString` property). The static property preserves the existing static-repository pattern without requiring DI injection. |
| `Repos/NewsRepo.cs` | Cleaned up: removed duplicate `Update(object)`/`Create(object)` overloads that threw `NotImplementedException`; added `!` null-suppressor for `Find()` return value (EF Core returns `T?`). |
| `Repos/CategoryRepo.cs` | Same cleanup as `NewsRepo`. |
| `Models/Category.cs` | Added `= null!` initialiser on `Name` to satisfy nullable analysis (EF Core populates it from the DB). |
| `Models/News.cs` | Added `= null!` initialisers on `Title`, `Description`, `Category`. |

### BLL — multi-targeted library

| File | Action |
|------|--------|
| `BLL.csproj` | Changed to `<TargetFrameworks>net10.0;netstandard2.0</TargetFrameworks>`. Packages (`Microsoft.CSharp`, `System.ComponentModel.Annotations`, `System.Data.DataSetExtensions`) made conditional on `netstandard2.0` only (BCL-included on `net10.0`). On `netstandard2.0`: excludes `Service/**` because the Service classes depend on `DAL.Repos` which is `net10.0`-only. |
| `Service/NewsService.cs` | Fixed broken `private static object Convert(NewsDTOs)` method (previously threw `NotImplementedException` and returned `object`, causing the wrong overload to be called). Renamed to `ConvertToEntity` with correct return type `News`. |
| `Service/CategoryService.cs` | Fixed `Name = category.Name ?? string.Empty` to handle nullable `CategoryDTOs.Name`. |
| `DTOs/NewsDTOs.cs` | Added `= null!` on `Title`/`Description`; changed `Category` navigation property to `Category?` (optional on a DTO). |
| `DTOs/CategoryDTOs.cs` | Marked `Name` as `string?` (no `[Required]` on the DTO; avoids nullable analysis warning). |

---

## Multi-targeting strategy (DAL / BLL)

The `netstandard2.0` target is kept for .NET Framework 4.6.1+ callers that have not yet been upgraded.
On `netstandard2.0` both libraries expose only the data-contract types (Models/DTOs); the data-access code
(EF Core context, repositories, BLL services) is excluded because `EntityFramework` 6.4.4 has no
`netstandard2.0` NuGet assets. This is intentional and documented here.

---

## Next steps

1. **EF Core migrations** — The EF6 migration files (`202304021429421_InitDB.*`, `Configuration.cs`) have been excluded from the `net10.0` build. To create a fresh schema on a new database run:
   ```
   cd DAL
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
2. **Static repository pattern** — The `NewsRepo`/`CategoryRepo` use a single static `CategoryDBContext` instance created at class initialisation time. This is not thread-safe for concurrent requests and leaks the context. A future refactor should inject `CategoryDBContext` as a scoped service via DI and remove the static instances.
3. **Connection string** — The default `ConnectionString` in `CategoryDBContext` and `appsettings.json` targets a local SQL Server instance with Windows auth. Update for test/prod environments via environment variable `ConnectionStrings__CategoryDB` or `appsettings.Production.json`.
4. **HTTPS redirect** — Consider adding `app.UseHttpsRedirection()` in `Program.cs` for production deployments.
5. **Swagger/OpenAPI** — Consider adding `builder.Services.AddEndpointsApiExplorer()` and `builder.Services.AddSwaggerGen()` for API documentation.
