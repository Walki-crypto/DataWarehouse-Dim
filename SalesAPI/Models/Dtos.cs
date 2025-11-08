namespace SalesAPI.Models;

/// <summary>
/// DTO for customer responses.
/// </summary>
public class CustomerDto
{
    public int CustomerID { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
}

/// <summary>
/// DTO for product responses.
/// </summary>
public class ProductDto
{
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

/// <summary>
/// DTO for order detail responses.
/// </summary>
public class OrderDetailDto
{
    public int OrderDetailID { get; set; }
    public int ProductID { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}

/// <summary>
/// DTO for order responses.
/// </summary>
public class OrderDto
{
    public int OrderID { get; set; }
    public int CustomerID { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public IEnumerable<OrderDetailDto>? OrderDetails { get; set; }
}
