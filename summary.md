# Migration Summary — Applayer.sln (.NET Framework 4.7.2 → .NET 10)

## Status: ✅ Build Succeeded — 0 Errors

`dotnet build Applayer.sln` exits with code 0. All three projects compile cleanly for their
respective target frameworks.

---

## Projects Migrated

| Project   | Before                         | After                                           |
|-----------|--------------------------------|-------------------------------------------------|
| Applayer  | Legacy Web App `.csproj`, net472 | SDK-style `Microsoft.NET.Sdk.Web`, `net10.0`   |
| BLL       | `netstandard2.0` (single TFM)  | Multi-target `net10.0;netstandard2.0`           |
| DAL       | `netstandard2.0` (single TFM)  | Multi-target `net10.0;netstandard2.0`           |

---

## Key Changes

### Applayer (Web API layer)
- Converted `Applayer.csproj` from legacy MSBuild format to `Microsoft.NET.Sdk.Web` SDK-style.
- Replaced `System.Web.Http` Web API 2 (`ApiController`, `HttpResponseMessage`,
  `Request.CreateResponse`) with ASP.NET Core (`ControllerBase`, `IActionResult`, `Ok()`,
  `BadRequest()`).
- Added `[ApiController]` to both controllers; added `[FromBody]` on POST parameters.
- Added `Program.cs` (minimal ASP.NET Core startup with `AddControllers` + `MapControllers`),
  replacing `Global.asax` and `WebApiConfig`.
- Added `appsettings.json` with connection string `CategoryDB` migrated from `Web.config`.
- Stubbed out `Global.asax.cs` and `App_Start/WebApiConfig.cs` (SDK auto-includes all `.cs`
  files; the stubs are valid C# no-ops).

### DAL (Data Access layer)
- Added `net10.0` target alongside `netstandard2.0`.
- **Replaced EF6 with EF Core** for both targets:
  - `net10.0`: `Microsoft.EntityFrameworkCore.SqlServer` 10.0.0
  - `netstandard2.0`: `Microsoft.EntityFrameworkCore.SqlServer` 3.1.32 (the last EF Core
    release targeting netstandard2.0)
- Removed EF6 migration files (`Migrations/*.cs`, `Migrations/*.resx`) from all TFM compilations
  — they use EF6-only types (`DbMigration`, `DbMigrationsConfiguration<>`) incompatible with
  EF Core. The files are retained on disk for reference.
- `CategoryDBContext` migrated from `base("name=CategoryDB")` EF6 pattern to EF Core
  `DbContextOptions<T>` constructor + `OnConfiguring` fallback; single implementation compiles
  against both EF Core 3.1 and 10.0.
- Removed bogus `Create(object)` / `Update(object)` overloads from `CategoryRepo` and
  `NewsRepo` — both were stubs throwing `NotImplementedException`.
- Pinned `Microsoft.Data.SqlClient` to 5.2.2 on `netstandard2.0` to resolve the NU1902/NU1903
  vulnerability advisories for version 1.1.3 (pulled transitively by EF Core 3.1).
- Pinned `System.Security.Cryptography.Xml` to 10.0.0 on `net10.0` target (see known issues).

### BLL (Business Logic layer)
- Added `net10.0` target alongside `netstandard2.0`; no code changes required.
- Fixed `NewsService.Convert(NewsDTOs)`: was returning `object` and throwing
  `NotImplementedException`, causing `Create` / `Update` operations to always fail at runtime.
  Changed return type to `News` and implemented the mapping properly (renamed to
  `ConvertToEntity` to disambiguate from the `News → NewsDTOs` overload).

---

## Remaining Warnings (Non-Blocking)

### NU1903 — `System.Security.Cryptography.Xml` 10.0.0 (high severity)
**Root cause:** The package is pulled transitively via `Microsoft.Data.SqlClient` 6.x (net10.0
target) and `Microsoft.Data.SqlClient` 5.2.2 (netstandard2.0 target). The NuGet advisory
database currently marks the same CVE set (GHSA-23rf-6693-g89p and 7 related advisories)
against all NuGet versions of this package, including 10.0.0. For `net10.0` apps, this assembly
is an **inbox runtime package** — the running app uses the .NET 10 runtime's built-in
implementation, not the NuGet package binary. The advisory does not represent a real runtime
vulnerability for a `net10.0` application on a fully-patched .NET 10 runtime.

**Resolution status:** No NuGet package version clears these advisory warnings; the NuGet
advisory DB needs to be updated by Microsoft to mark a specific 10.x patch as safe. Track the
advisories periodically and re-run `dotnet list package --vulnerable --include-transitive` after
.NET 10 patch releases.

---

## Next Steps

1. **EF Core migrations for the database:** The EF6 migration files have been excluded from
   compilation. To manage schema changes going forward, run:
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate --project DAL --startup-project Applayer
   dotnet ef database update --project DAL --startup-project Applayer
   ```
   For an existing database, create a baseline empty migration or scaffold from the existing
   schema using `dotnet ef dbcontext scaffold`.

2. **Refactor static repository pattern to use DI:** `CategoryRepo` and `NewsRepo` use a static
   `CategoryDBContext` instance initialised at class-load time. For ASP.NET Core, inject
   `CategoryDBContext` via constructor and register it with `builder.Services.AddDbContext<>()`
   in `Program.cs`. This improves testability, connection lifecycle management, and lets the
   connection string be supplied from `appsettings.json` via `IConfiguration` rather than the
   hardcoded fallback in `OnConfiguring`.

3. **Connection string for production:** The fallback in `CategoryDBContext.OnConfiguring` uses
   a hardcoded local SQL Server connection string. For deployed environments, override this
   through `appsettings.{Environment}.json` or environment variables once DI injection (item 2)
   is in place.

4. **Delete legacy files no longer needed:**
   - `Applayer/Web.config` (replaced by `appsettings.json`)
   - `Applayer/Web.Debug.config`, `Applayer/Web.Release.config`
   - `Applayer/Global.asax` (markup file; stub `.cs` already in place)
   - `Applayer/packages.config` (replaced by `<PackageReference>` in `.csproj`)
   - `DAL/App.config` (EF6 provider config; no longer used by EF Core)
   - `DAL/Migrations/*` files (EF6 migration artefacts — retain for historical reference only)
