using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesAPI.Data;

namespace SalesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly SalesDbContext _context;

    public OrdersController(SalesDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new
            {
                o.OrderID,
                o.CustomerID,
                CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                o.OrderDate,
                o.Status
            })
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Where(o => o.OrderID == id)
            .Select(o => new
            {
                o.OrderID,
                o.CustomerID,
                CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                o.OrderDate,
                o.Status,
                OrderDetails = o.OrderDetails.Select(od => new
                {
                    od.OrderDetailID,
                    od.ProductID,
                    ProductName = od.Product.ProductName,
                    od.Quantity,
                    od.TotalPrice
                })
            })
            .FirstOrDefaultAsync();

        if (order == null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetOrderCount()
    {
        var count = await _context.Orders.CountAsync();
        return Ok(count);
    }
}

