namespace E_Commerce_Web_API.Models
{
    public class Product
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public decimal price { get; set; }
        public decimal? StockQuantity { get; set; }
        public int categoryId { get; set; }
        public Category? Category { get; set; }
       
    }
}
