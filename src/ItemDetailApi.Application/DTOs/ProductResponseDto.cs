namespace ItemDetailApi.Application.DTOs
{
    public class ProductResponseDto
    {
        public ProductDto Product { get; set; } = new ProductDto(); 
    }

    public class ProductDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal OriginalPrice { get; set; }
        public string Condition { get; set; } = "new";
        public int Stock { get; set; }
        public bool FreeShipping { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new List<string>();
        public SellerDto Seller { get; set; } = new SellerDto();
        public CategoryDto Category { get; set; } = new CategoryDto();
        public ProductDetailsDto Details { get; set; } = new ProductDetailsDto();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class SellerDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Reputation { get; set; }
        public int Sales { get; set; }
        public string Logo { get; set; } = string.Empty;
        public bool Premium { get; set; }
        public SellerLocationDto Location { get; set; } = new SellerLocationDto();
    }

   
}