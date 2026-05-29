using api_catalog_service.Data;
using api_catalog_service.Repositories;
using api_catalog_service.Services;
using api_catalog_service.Services.api_catalog_service.Services;
using Microsoft.EntityFrameworkCore;
using NAGP.Authentication;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/catalog-service-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("🚀 Catalog Service starting...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    // ==================== DATABASE ====================
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Server=localhost;Database=CatalogServiceDB;User Id=appUser;Password=Test@#1234567;Encrypt=false;TrustServerCertificate=true;Connection Timeout=30;";

    Log.Information("Database Connection: {ConnectionString}", connectionString);

    builder.Services.AddDbContext<CatalogDbContext>(options =>
        options.UseSqlServer(connectionString));

    Log.Information("✅ Database configured");

    // ==================== REPOSITORIES ====================
    builder.Services.AddScoped<IProductRepository, ProductRepository>();

    // ==================== SERVICES ====================
    builder.Services.AddScoped<IProductService, ProductService>();

    // ==================== API ====================
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.CustomSchemaIds(type =>
        {
            // For anonymous types, give them a simple name
            if (type.Name.Contains("AnonymousType"))
            {
                return $"Model_{Guid.NewGuid().ToString().Substring(0, 8)}";
            }

            // For normal types, use their name without generics
            var name = type.Name.Split('`')[0];
            return name;
        });
    });
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    // Add authentication services
    //builder.Services.AddHttpContextAccessor();
    //builder.Services.AddScoped<UserContext>();
    //builder.Services.AddScoped<AuthorizationHelper>();

    var app = builder.Build();

    // Add authentication middleware (BEFORE routing)
    app.UseMiddleware<AuthenticationMiddleware>();

    // ==================== APPLY MIGRATIONS & SEED DATA ====================
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

        try
        {
            // Check if database exists
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

            if (pendingMigrations.Any())
            {
                Log.Information("📦 Pending migrations found. Applying migrations...");
                await dbContext.Database.MigrateAsync();
                Log.Information("✅ Migrations applied successfully");
            }
            else
            {
                Log.Information("✅ Database is up to date. No migrations needed.");
            }

            // Seed data only if database is ready
            await ProductSeeder.SeedProductsAsync(dbContext);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "❌ Error during database migration or seeding");
            throw;
        }
    }

    // ==================== MIDDLEWARE ====================
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseCors("AllowAll");
    app.UseAuthorization();
    app.MapControllers();

    // ==================== HEALTH CHECK ====================
    app.MapGet("/health", () => new { status = "Healthy" });

    Log.Information("✅ Catalog Service started successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Catalog Service terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}