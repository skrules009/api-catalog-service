# Product Data Seeding Guide

## Overview
This guide explains how the product seeding system works in the api-catalog-service. The system automatically seeds the database with 20 men's products on first startup.

## Files Created

### 1. **JSON Seed File**
- **Location**: `api-catalog-service/Data/seeds/products-men-seed.json`
- **Contents**: 20 realistic men's products with:
  - Product names and descriptions
  - Realistic prices
  - Product images from Unsplash (high-quality, royalty-free)
  - Stock quantities
  - SKU codes
  - All products in "Mens" category

### 2. **Seeding Service**
- **Location**: `api-catalog-service/Services/ProductSeederService.cs`
- **Functionality**:
  - `SeedProductsAsync()` - Seeds products from JSON file (only if database is empty)
  - `ReseedProductsAsync()` - Clears all products and reseeds from JSON file
  - Handles file reading, JSON parsing, and database operations
  - Includes comprehensive error handling and logging

### 3. **Model Updates**
- **Modified**: `api-catalog-service/Models/Product.cs`
  - Added `ImageUrl` field (500 chars max)
- **Updated DTOs**:
  - `CreateProductDto.cs` - Added ImageUrl field
  - `ProductDto.cs` - Added ImageUrl field

### 4. **API Endpoint**
- **Route**: `POST /api/products/reseed`
- **Purpose**: Manually trigger database reseed (development/testing)
- **Warning**: ⚠️ This will delete ALL existing products and reseed from the JSON file

## How It Works

### Automatic Seeding on Startup
1. Application starts and creates database context
2. Database migrations are applied
3. `ProductSeederService.SeedProductsAsync()` is called automatically
4. Service checks if database is empty
5. If empty, reads `products-men-seed.json` file
6. Parses JSON and creates Product entities
7. Saves 20 products to database
8. Service logs all operations

### Manual Reseeding
You can reseed the database at any time via the API:

```bash
POST http://localhost:5000/api/products/reseed
```

Response (Success):
```json
{
  "message": "Products reseeded successfully from seed file"
}
```

## Integration Points

### 1. Program.cs
```csharp
// Service Registration
builder.Services.AddScoped<ProductSeederService>();

// Automatic Seeding After Migrations
using (var scope = app.Services.CreateScope())
{
    var seederService = scope.ServiceProvider.GetRequiredService<ProductSeederService>();
    await seederService.SeedProductsAsync();
}
```

### 2. ProductsController
```csharp
// Constructor includes ProductSeederService
public ProductController(
    IProductService productService,
    ProductSeederService seederService,
    ILogger<ProductController> logger)

// Reseed endpoint
[HttpPost("reseed")]
public async Task<IActionResult> ReseedProducts()
```

## Product Data Structure

Each product in the JSON file contains:

```json
{
  "name": "Product Name",
  "description": "Detailed product description",
  "price": 29.99,
  "category": "Mens",
  "sku": "UNIQUE-SKU",
  "imageUrl": "https://images.unsplash.com/...",
  "stock": 100,
  "status": "Active"
}
```

## 20 Seeded Products

| # | Product | Price | Stock |
|---|---------|-------|-------|
| 1 | Classic Cotton T-Shirt | $19.99 | 150 |
| 2 | Slim Fit Jeans | $49.99 | 120 |
| 3 | Oxford Button-Down Shirt | $39.99 | 100 |
| 4 | Casual Chino Shorts | $29.99 | 140 |
| 5 | Crew Neck Sweater | $44.99 | 95 |
| 6 | Formal Black Blazer | $99.99 | 60 |
| 7 | Tank Top Undershirt | $14.99 | 200 |
| 8 | Athletic Performance Polo | $34.99 | 130 |
| 9 | Denim Jacket | $69.99 | 80 |
| 10 | Henley Long Sleeve | $24.99 | 110 |
| 11 | Cargo Work Pants | $54.99 | 90 |
| 12 | V-Neck T-Shirt | $18.99 | 160 |
| 13 | Zip Hoodie | $44.99 | 125 |
| 14 | Plaid Flannel Shirt | $34.99 | 100 |
| 15 | Striped Casual Shirt | $39.99 | 95 |
| 16 | Slim Fit Chinos | $44.99 | 110 |
| 17 | Lightweight Windbreaker | $59.99 | 75 |
| 18 | Graphic Print T-Shirt | $21.99 | 135 |
| 19 | Puffer Vest | $49.99 | 85 |
| 20 | Premium Wool Sweater | $79.99 | 70 |

## Logging Output

When the service starts, you'll see logs like:

```
✅ Database migrations completed successfully
🌱 Starting product seeding...
📦 Found 20 products to seed
✅ Successfully seeded 20 products to database
✅ Database seeding completed successfully
```

Or if database already has products:
```
✅ Database already contains products. Skipping seeding.
```

## Development Workflow

### First Time Setup
1. Clone repository
2. Update database connection string in `appsettings.json`
3. Run application
4. Database migrations run automatically
5. 20 products are seeded automatically
6. Application is ready with sample data

### Reset Products During Development
```bash
# Make a POST request to reseed endpoint
POST http://localhost:5000/api/products/reseed
```

This clears all products and reloads from the JSON seed file.

## Customization

### Add More Products
1. Edit `Data/seeds/products-men-seed.json`
2. Add new product objects following the same structure
3. Run reseed endpoint or restart application

### Change Image URLs
Replace URLs in the JSON file. Supported sources:
- Unsplash: https://unsplash.com
- Pexels: https://pexels.com
- Pixabay: https://pixabay.com

### Add New Categories
1. Create new seed file (e.g., `products-women-seed.json`)
2. Create new method or parameter in `ProductSeederService`
3. Add new endpoint in controller

## Technical Details

### File Handling
- Relative path: `Data/seeds/products-men-seed.json`
- Works from application root directory
- Case-insensitive JSON parsing
- Comprehensive error handling for missing files

### Database Operations
- Only seeds if no products exist
- Uses Entity Framework Core
- Async/await throughout
- Transaction-safe operations

### Error Handling
- File not found → Logged warning, seeding skipped
- JSON parse error → Logged error, seeding skipped
- Database error → Logged warning, app continues with migration

## API Responses

### Get All Products
```
GET /api/products
Response: 200 OK - List of ProductDto with ImageUrl included
```

### Create Product
```
POST /api/products
Body includes imageUrl field
```

### Reseed Products
```
POST /api/products/reseed
Response: 200 OK or 500 Error
⚠️ Deletes all existing products first
```

## Next Steps

1. ✅ Review seeded products via GET /api/products
2. ✅ Test product creation with custom images
3. ✅ Configure additional categories and seed files
4. ✅ Implement product image storage service (future enhancement)
5. ✅ Add search/filter functionality for images

## Troubleshooting

### Seed file not found
- Check path: `Data/seeds/products-men-seed.json`
- Ensure file exists and is readable
- Check application working directory

### Products not seeding on startup
- Check database connection string
- Verify migrations ran successfully
- Check log file for errors
- Ensure database is empty (no existing products)

### Reseed endpoint returns 500
- Check logs for specific error
- Verify database connection
- Ensure JSON file is valid

## Future Enhancements

- [ ] Image upload/storage service
- [ ] Multiple seed files for different categories
- [ ] Seed file validation
- [ ] Product image URL verification
- [ ] Batch import from CSV/Excel
- [ ] Product variant seeding
