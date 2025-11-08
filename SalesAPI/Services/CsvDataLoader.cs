using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;
using SalesAPI.Data;
using SalesAPI.Models;
using System.Globalization;

namespace SalesAPI.Services;

public class CsvDataLoader
{
    private readonly SalesDbContext _context;
    private readonly ILogger<CsvDataLoader> _logger;

    public CsvDataLoader(SalesDbContext context, ILogger<CsvDataLoader> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task LoadCustomersAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            _logger.LogWarning($"File not found: {filePath}");
            return;
        }

        var customers = new List<Customer>();
        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null
        }))
        {
            await foreach (var record in csv.GetRecordsAsync<Customer>())
            {
                var customer = new Customer
                {
                    FirstName = record.FirstName,
                    LastName = record.LastName,
                    Email = record.Email,
                    Phone = record.Phone,
                    City = record.City,
                    Country = record.Country
                };
                customers.Add(customer);
            }
        }

        if (customers.Any())
        {
            _context.Customers.AddRange(customers);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Loaded {customers.Count} customers from {filePath}");
        }
    }

    public async Task LoadProductsAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            _logger.LogWarning($"File not found: {filePath}");
            return;
        }

        var products = new List<Product>();
        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null
        }))
        {
            await foreach (var record in csv.GetRecordsAsync<Product>())
            {
                products.Add(record);
            }
        }

        if (products.Any())
        {
            _context.Products.AddRange(products);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Loaded {products.Count} products from {filePath}");
        }
    }

    public async Task LoadOrdersAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            _logger.LogWarning($"File not found: {filePath}");
            return;
        }

        var orders = new List<Order>();
        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null
        }))
        {
            await foreach (var record in csv.GetRecordsAsync<Order>())
            {
                orders.Add(record);
            }
        }

        if (orders.Any())
        {
            _context.Orders.AddRange(orders);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Loaded {orders.Count} orders from {filePath}");
        }
    }

    public async Task LoadOrderDetailsAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            _logger.LogWarning($"File not found: {filePath}");
            return;
        }

        var orderDetails = new List<OrderDetail>();
        int orderDetailId = 1;
        
        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null
        }))
        {
            await foreach (var record in csv.GetRecordsAsync<dynamic>())
            {
                orderDetails.Add(new OrderDetail
                {
                    OrderDetailID = orderDetailId++,
                    OrderID = int.Parse(record.OrderID.ToString()),
                    ProductID = int.Parse(record.ProductID.ToString()),
                    Quantity = int.Parse(record.Quantity.ToString()),
                    TotalPrice = decimal.Parse(record.TotalPrice.ToString())
                });
            }
        }

        if (orderDetails.Any())
        {
            // Procesar en lotes para mejor rendimiento
            const int batchSize = 1000;
            for (int i = 0; i < orderDetails.Count; i += batchSize)
            {
                var batch = orderDetails.Skip(i).Take(batchSize);
                _context.OrderDetails.AddRange(batch);
                await _context.SaveChangesAsync();
            }
            _logger.LogInformation($"Loaded {orderDetails.Count} order details from {filePath}");
        }
    }

    public async Task LoadAllDataAsync(string basePath)
    {
        _logger.LogInformation("Starting data load from CSV files...");

        // Limpiar datos existentes
        _context.OrderDetails.RemoveRange(_context.OrderDetails);
        _context.Orders.RemoveRange(_context.Orders);
        _context.Products.RemoveRange(_context.Products);
        _context.Customers.RemoveRange(_context.Customers);
        await _context.SaveChangesAsync();

        // Cargar en orden: Customers -> Products -> Orders -> OrderDetails
        await LoadCustomersAsync(Path.Combine(basePath, "customers.csv"));
        await LoadProductsAsync(Path.Combine(basePath, "products.csv"));
        await LoadOrdersAsync(Path.Combine(basePath, "orders.csv"));
        await LoadOrderDetailsAsync(Path.Combine(basePath, "order_details.csv"));

        _logger.LogInformation("Data load completed successfully!");
    }
}

