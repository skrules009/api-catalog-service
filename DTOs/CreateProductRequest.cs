namespace api_catalog_service.DTOs
{
    public class CreateProductRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string Sku { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; }    
    }
}