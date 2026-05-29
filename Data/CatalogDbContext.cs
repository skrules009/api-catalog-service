using api_catalog_service.Models;
using Microsoft.EntityFrameworkCore;

namespace api_catalog_service.Data
{
    public class CatalogDbContext : DbContext
    {
        public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
