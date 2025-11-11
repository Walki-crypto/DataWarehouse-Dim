using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesAPI.Data;

namespace SalesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly SalesDbContext _context;

    public ProductsController(SalesDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var products = await _context.Products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new
            {
                p.ProductID,
                p.ProductName,
                p.Category,
                p.Price,
                p.Stock
            })
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetProduct(int id)
    {
        var product = await _context.Products
            .Where(p => p.ProductID == id)
            .Select(p => new
            {
                p.ProductID,
                p.ProductName,
                p.Category,
                p.Price,
                p.Stock
            })
            .FirstOrDefaultAsync();

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetProductCount()
    {
        var count = await _context.Products.CountAsync();
        return Ok(count);
    }
}

