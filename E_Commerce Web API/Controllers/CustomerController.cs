using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using E_Commerce_Web_API.Models;
using Microsoft.AspNetCore.Mvc;
using E_Commerce_Web_API.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace E_Commerce_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CustomerController(AppDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _context.Set<Customer>().ToListAsync();
            return Ok(customers);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var customer = await _context.Set<Customer>().FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var Customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.Phone,
                Address = dto.Address
            };
            _context.Set<Customer>().Add(Customer);
            await _context.SaveChangesAsync();
            return Ok(Customer);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, Customer customer)
        {
            if (id != customer.Id)
            {
                return BadRequest();
            }
            _context.Entry(customer).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Customer updated successfully",
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Set<Customer>().FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            _context.Set<Customer>().Remove(customer);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Customer deleted successfully",
            });
        }
    }
}
