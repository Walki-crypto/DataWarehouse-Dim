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

    /// <summary>
    /// Returns a paginated list of customers.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SalesAPI.Models.CustomerDto>), 200)]
    public async Task<ActionResult<IEnumerable<SalesAPI.Models.CustomerDto>>> GetCustomers([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var customers = await _context.Customers
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new SalesAPI.Models.CustomerDto
            {
                CustomerID = c.CustomerID,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                City = c.City,
                Country = c.Country
            })
            .ToListAsync();

        return Ok(customers);
    }

    /// <summary>
    /// Returns a single customer by id.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SalesAPI.Models.CustomerDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<SalesAPI.Models.CustomerDto>> GetCustomer(int id)
    {
        var customer = await _context.Customers
            .Where(c => c.CustomerID == id)
            .Select(c => new SalesAPI.Models.CustomerDto
            {
                CustomerID = c.CustomerID,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                City = c.City,
                Country = c.Country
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

