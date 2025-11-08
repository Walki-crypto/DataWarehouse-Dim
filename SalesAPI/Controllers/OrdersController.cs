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

    /// <summary>
    /// Returns a paginated list of orders.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SalesAPI.Models.OrderDto>), 200)]
    public async Task<ActionResult<IEnumerable<SalesAPI.Models.OrderDto>>> GetOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new SalesAPI.Models.OrderDto
            {
                OrderID = o.OrderID,
                CustomerID = o.CustomerID,
                CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                OrderDate = o.OrderDate,
                Status = o.Status
            })
            .ToListAsync();

        return Ok(orders);
    }

    /// <summary>
    /// Returns a single order with details by id.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SalesAPI.Models.OrderDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<SalesAPI.Models.OrderDto>> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Where(o => o.OrderID == id)
            .Select(o => new SalesAPI.Models.OrderDto
            {
                OrderID = o.OrderID,
                CustomerID = o.CustomerID,
                CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                OrderDate = o.OrderDate,
                Status = o.Status,
                OrderDetails = o.OrderDetails.Select(od => new SalesAPI.Models.OrderDetailDto
                {
                    OrderDetailID = od.OrderDetailID,
                    ProductID = od.ProductID,
                    ProductName = od.Product.ProductName,
                    Quantity = od.Quantity,
                    TotalPrice = od.TotalPrice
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

