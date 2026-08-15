namespace E_Commerce_Web_API.DTOs
{
    public class OrderDto
    {
        public int CustomerId { get; set; }
        public List<OrderitemDto>? Orderitems { get; set; } = null;
    }

}
