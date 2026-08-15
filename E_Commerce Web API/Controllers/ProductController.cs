using E_Commerce_Web_API.DTOs;
using E_Commerce_Web_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace E_Commerce_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
       
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Set<Product>().Include(p => p.Category).ToListAsync();
            return Ok(products);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _context.Set<Product>().Include(p => p.Category).FirstOrDefaultAsync(p => p.id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            var category = await _context.Categories.FindAsync(dto.CategoryId);

            if (category == null)
            {
                return BadRequest("Invalid category ID");
            }
            var product = new Product
            {
                name = dto.Name,
                description = dto.Description,
                price = dto.Price,
                StockQuantity = dto.StockQuantity,
                categoryId = dto.CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            if (id != product.id)
            {
                return BadRequest();
            }
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Product updated successfully",
                
            });
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Set<Product>().FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            _context.Set<Product>().Remove(product);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Product deleted successfully"
            });
        }
    }

}
