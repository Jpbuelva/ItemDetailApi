namespace ItemDetailApi.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal OriginalPrice { get; set; }
        public string Condition { get; set; } = "new";
        public int Stock { get; set; }
        public bool FreeShipping { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new List<string>();
        public string SellerId { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;
        public ProductDetails Details { get; set; } = new ProductDetails();
    }

    public class ProductDetails
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Warranty { get; set; } = string.Empty;
        public Dictionary<string, string> Specifications { get; set; } = new Dictionary<string, string>();
    }
}