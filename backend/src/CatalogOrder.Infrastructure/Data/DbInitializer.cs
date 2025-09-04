using Microsoft.EntityFrameworkCore;

namespace CatalogOrder.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ModelBuilder modelBuilder)
        {
            // Model configuration only - seeding is handled by DatabaseSeeder
            // This keeps the DbInitializer clean and focused on configuration
        }
    }
}
