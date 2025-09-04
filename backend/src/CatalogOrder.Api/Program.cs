using CatalogOrder.Api.Middleware;
using CatalogOrder.Application.Customers;
using CatalogOrder.Application.Orders;
using CatalogOrder.Application.Products;
using CatalogOrder.Domain.Repositories;
using CatalogOrder.Infrastructure.Data;
using CatalogOrder.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Serilog;

// Configure Serilog early to capture startup logs
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.File("logs/catalog-order-.log", 
        rollingInterval: RollingInterval.Day,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .Enrich.FromLogContext()
    .MinimumLevel.Information()
    .CreateLogger();

try
{
    Log.Information("🚀 Starting CatalogOrder API application");

    var builder = WebApplication.CreateBuilder(args);

    // Configure Serilog as the logging provider
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .WriteTo.Console(
            outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
        .WriteTo.File("logs/catalog-order-.log", 
            rollingInterval: RollingInterval.Day,
            outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
        .Enrich.FromLogContext()
        .MinimumLevel.Information());

    // Add services to the container.
    builder.Services.AddControllers();

    // Add DbContext
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Add Repositories
    builder.Services.AddScoped<IProductRepository, ProductRepository>();
    builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
    builder.Services.AddScoped<IOrderRepository, OrderRepository>();

    // Add Services
    builder.Services.AddScoped<IProductService, ProductService>();
    builder.Services.AddScoped<ICustomerService, CustomerService>();
    builder.Services.AddScoped<IOrderService, OrderService>();

    // Add Database Seeder
    builder.Services.AddScoped<DatabaseSeeder>();

    // Add CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAngular", policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    var app = builder.Build();

    // Initialize database (migrate and seed data)
    using (var scope = app.Services.CreateScope())
    {
        try
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
            
            Log.Information("🔄 Applying database migrations...");
            await context.Database.MigrateAsync();
            Log.Information("✅ Database migrations applied successfully");
            
            Log.Information("🌱 Starting database seeding...");
            await seeder.SeedAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "❌ Error occurred during database initialization");
            throw;
        }
    }

    // Configure the HTTP request pipeline.
    
    // Add Serilog request logging middleware (must be early in pipeline)
    app.UseMiddleware<RequestLoggingMiddleware>();
    
    app.UseCors("AllowAngular");

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    Log.Information("🔧 Application configured successfully");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "❌ Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
