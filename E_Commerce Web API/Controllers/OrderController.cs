using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;
        public OrderController(AppDbContext context)
        {
            _context = context;
        }
       

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _context.Set<Order>().Include(o => o.Customer).Include(o => o.Orderitems).ToListAsync();
            return Ok(orders);
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderDto dto)
        {
            var customer = await _context.Set<Customer>().FindAsync(dto.CustomerId);
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                Orderitems = new List<Orderitem>()
            };
            if (customer == null)
            {
                return BadRequest("Invalid customer ID");
            }
            if (dto.Orderitems == null || !dto.Orderitems.Any())
            {
                return BadRequest("Order must have at least one order item");
            }
            foreach (var item in dto.Orderitems)
            {
                var product = await _context.Set<Product>().FindAsync(item.ProductId);
                if (product == null)
                {
                    return BadRequest($"Invalid product ID: {item.ProductId}");
                }
                if (item.Quantity <= 0)
                {
                    return BadRequest("Quantity must be greater than zero");
                }
                if (product.StockQuantity < item.Quantity)
                {
                    return BadRequest("Insufficient stock quantity");
                }
                var orderItem = new Orderitem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.price,
                    TotalPrice = product.price * item.Quantity
                 };
                product.StockQuantity -= item.Quantity;
                order.Orderitems.Add(orderItem);
                
            }
            order.TotalAmount = order.Orderitems.Sum(i => i.TotalPrice);
            order.OrderDate = DateTime.UtcNow;
            
            _context.Set<Order>().Add(order);
            await _context.SaveChangesAsync();
            return Ok(order);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _context.Set<Order>().Include(o => o.Customer).Include(o => o.Orderitems).FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, Order order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }
            _context.Entry(order).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Order updated successfully",
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Set<Order>().FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            _context.Set<Order>().Remove(order);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Order deleted successfully",
            });
        }
    }
}
