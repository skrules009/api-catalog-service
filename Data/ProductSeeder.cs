using api_catalog_service.Models;
using System.Text.Json;

namespace api_catalog_service.Data
{
    public class ProductSeeder
    {
        public static async Task SeedProductsAsync(CatalogDbContext context)
        {
            try
            {
                // Check if products already exist
                if (context.Products.Any())
                {
                    Console.WriteLine("⚠️ Products already exist in the database. Skipping seed data.");
                    return;
                }

                Console.WriteLine("🌱 Seeding products...");

                // Read seed data from JSON file - Use Path.Combine for cross-platform compatibility
                var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "seeds", "products-men-seed.json");

                if (!File.Exists(jsonPath))
                {
                    Console.WriteLine($"❌ Seed data file not found: {jsonPath}");
                    return;
                }

                var jsonContent = await File.ReadAllTextAsync(jsonPath);
                var seedProducts = JsonSerializer.Deserialize<List<SeedProductDto>>(jsonContent);

                if (seedProducts == null || seedProducts.Count == 0)
                {
                    Console.WriteLine("❌ No products found in seed data.");
                    return;
                }

                // Convert DTOs to Products and add to context
                var products = new List<Product>();
                foreach (var seedProduct in seedProducts)
                {
                    var product = new Product
                    {
                        Name = seedProduct.name,
                        Description = seedProduct.description,
                        Price = seedProduct.price,
                        Category = seedProduct.category,
                        Sku = seedProduct.sku,
                        Stock = seedProduct.stock,
                        Status = seedProduct.status,
                        CreatedAt = DateTime.UtcNow,
                        ImageUrl= seedProduct.imageUrl
                    };

                    products.Add(product);
                }

                // Add all products to context
                
                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();

                Console.WriteLine($"✅ Successfully seeded {products.Count} products!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error seeding products: {ex.Message}");
                throw;
            }
        }

        // DTO for deserializing seed data
        private class SeedProductDto
        {
            public string name { get; set; }
            public string description { get; set; }
            public decimal price { get; set; }
            public string category { get; set; }
            public string sku { get; set; }
            public int stock { get; set; }
            public string status { get; set; }
            public string imageUrl { get; set; }
        }
    }
}
