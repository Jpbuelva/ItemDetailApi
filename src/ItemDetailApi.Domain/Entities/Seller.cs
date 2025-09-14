namespace ItemDetailApi.Domain.Entities
{
    public class Seller : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Reputation { get; set; }
        public int Sales { get; set; }
        public string Logo { get; set; } = string.Empty;
        public bool Premium { get; set; }
        public SellerLocation Location { get; set; } = new SellerLocation();
    }

    public class SellerLocation
    {
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}