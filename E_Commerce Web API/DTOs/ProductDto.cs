namespace E_Commerce_Web_API.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal StockQuantity { get; set; }
        public int CategoryId { get; set; }

    }
}
