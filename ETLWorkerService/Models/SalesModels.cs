namespace ETLWorkerService.Models;

// Modelo para FactSales
public class SalesFact
{
    public long SalesKey { get; set; }
    public string? SalesID { get; set; }
    public int LineNumber { get; set; }
    public int DateKey { get; set; }
    public int ProductKey { get; set; }
    public int? CustomerKey { get; set; }
    public int? StoreKey { get; set; }
    public int? SalespersonKey { get; set; }
    public int? ChannelKey { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal CostAmount { get; set; }
    public decimal ProfitAmount { get; set; }
    public string? Currency { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

// Modelo para DimProduct
public class Product
{
    public int ProductKey { get; set; }
    public string? ProductID { get; set; }
    public string? SKU { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? SubCategory { get; set; }
    public string? Brand { get; set; }
    public decimal? StandardCost { get; set; }
    public decimal? RetailPrice { get; set; }
    public decimal? CurrentPrice { get; set; }
    public string? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

// Modelo para DimCustomer
public class Customer
{
    public int CustomerKey { get; set; }
    public string? CustomerID { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Country { get; set; }
    public string? Region { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string? CustomerType { get; set; }
    public DateTime? RegisterDate { get; set; }
    public string? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

