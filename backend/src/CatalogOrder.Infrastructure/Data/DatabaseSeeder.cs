using CatalogOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CatalogOrder.Infrastructure.Data
{
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DatabaseSeeder> _logger;

        public DatabaseSeeder(ApplicationDbContext context, ILogger<DatabaseSeeder> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                // Check if we already have data
                var hasProducts = await _context.Products.AnyAsync();
                var hasCustomers = await _context.Customers.AnyAsync();

                if (hasProducts && hasCustomers)
                {
                    _logger.LogInformation("📦 Database already contains seed data, skipping seeding");
                    return;
                }

                _logger.LogInformation("🌱 Starting database seeding...");

                // Seed Products if not exists
                if (!hasProducts)
                {
                    await SeedProductsAsync();
                }

                // Seed Customers if not exists
                if (!hasCustomers)
                {
                    await SeedCustomersAsync();
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("✅ Database seeding completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error occurred during database seeding");
                throw;
            }
        }

        private async Task SeedProductsAsync()
        {
            _logger.LogInformation("🏷️ Seeding products...");

            var productNames = new[]
            {
                "Smart TV 55\"", "Laptop Pro", "Gaming Console", "Wireless Headphones", "Smartphone X",
                "Tablet Air", "Smartwatch Pro", "Digital Camera", "Bluetooth Speaker", "Coffee Maker",
                "Robot Vacuum", "Air Purifier", "Microwave Oven", "Refrigerator", "Washing Machine",
                "Dishwasher", "Air Conditioner", "Electric Kettle", "Blender Pro", "Food Processor"
            };

            var products = new List<Product>();

            for (int i = 0; i < 20; i++)
            {
                var product = new Product
                {
                    Id = Guid.Parse($"11111111-1111-1111-1111-{i + 1:D12}"),
                    Name = productNames[i],
                    Sku = $"SKU-{i + 1:D5}",
                    Price = 100.00m + (i * 50.00m),
                    StockQuantity = 100 + (i * 5),
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc)
                };
                products.Add(product);
            }

            await _context.Products.AddRangeAsync(products);
            _logger.LogInformation("📦 Added {ProductCount} products", products.Count);
        }

        private async Task SeedCustomersAsync()
        {
            _logger.LogInformation("👥 Seeding customers...");

            var customerNames = new[]
            {
                "John Smith", "Maria Garcia", "David Johnson", "Sarah Brown", "Michael Lee",
                "Emma Wilson", "James Taylor", "Laura Martinez", "Robert Anderson", "Patricia Moore"
            };

            var customers = new List<Customer>();

            for (int i = 0; i < 10; i++)
            {
                var customer = new Customer
                {
                    Id = Guid.Parse($"22222222-2222-2222-2222-{i + 1:D12}"),
                    Name = customerNames[i],
                    Email = customerNames[i].ToLower().Replace(" ", ".") + "@example.com",
                    Document = $"DOC{i + 1:D8}",
                    CreatedAt = new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc)
                };
                customers.Add(customer);
            }

            await _context.Customers.AddRangeAsync(customers);
            _logger.LogInformation("👤 Added {CustomerCount} customers", customers.Count);
        }
    }
}
