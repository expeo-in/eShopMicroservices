using Catalog.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Data
{
    public static class CatalogDbContextSeed
    {
        public static async Task SeedAsync(CatalogDbContext context, ILogger logger)
        {
            try
            {
                if (!await context.Products.AnyAsync())
                {
                    context.Products.AddRange(GetPreconfiguredProducts());
                    await context.SaveChangesAsync();
                    logger.LogInformation("Seed database associated with CatalogContext completed.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }

        private static IEnumerable<Product> GetPreconfiguredProducts()
        {
            return new List<Product>
        {
            new() { Id = Guid.NewGuid(), Name = "Wireless Mouse", Category = "Electronics", Description = "Ergonomic wireless mouse", Price = 25.50m, ImageFile = "mouse.png" },
            new() { Id = Guid.NewGuid(), Name = "Mechanical Keyboard", Category = "Electronics", Description = "RGB Backlit keyboard", Price = 89.99m, ImageFile = "keyboard.png" },
            new() { Id = Guid.NewGuid(), Name = "Coffee Mug", Category = "Home", Description = "Ceramic 12oz mug", Price = 12.00m, ImageFile = "mug.png" }
        };
        }
    }
}
