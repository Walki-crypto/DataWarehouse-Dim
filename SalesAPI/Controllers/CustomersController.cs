using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesAPI.Data;

namespace SalesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly SalesDbContext _context;

    public CustomersController(SalesDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetCustomers([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var customers = await _context.Customers
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new
            {
                c.CustomerID,
                c.FirstName,
                c.LastName,
                c.Email,
                c.Phone,
                c.City,
                c.Country
            })
            .ToListAsync();

        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetCustomer(int id)
    {
        var customer = await _context.Customers
            .Where(c => c.CustomerID == id)
            .Select(c => new
            {
                c.CustomerID,
                c.FirstName,
                c.LastName,
                c.Email,
                c.Phone,
                c.City,
                c.Country
            })
            .FirstOrDefaultAsync();

        if (customer == null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetCustomerCount()
    {
        var count = await _context.Customers.CountAsync();
        return Ok(count);
    }
}

