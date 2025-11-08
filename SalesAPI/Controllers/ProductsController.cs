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

    /// <summary>
    /// Returns a paginated list of products.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SalesAPI.Models.ProductDto>), 200)]
    public async Task<ActionResult<IEnumerable<SalesAPI.Models.ProductDto>>> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var products = await _context.Products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new SalesAPI.Models.ProductDto
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                Category = p.Category,
                Price = p.Price,
                Stock = p.Stock
            })
            .ToListAsync();

        return Ok(products);
    }

    /// <summary>
    /// Returns a single product by id.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SalesAPI.Models.ProductDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<SalesAPI.Models.ProductDto>> GetProduct(int id)
    {
        var product = await _context.Products
            .Where(p => p.ProductID == id)
            .Select(p => new SalesAPI.Models.ProductDto
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                Category = p.Category,
                Price = p.Price,
                Stock = p.Stock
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

