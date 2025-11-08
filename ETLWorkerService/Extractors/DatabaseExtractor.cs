using ETLWorkerService.Interfaces;
using ETLWorkerService.Models;
using Microsoft.EntityFrameworkCore;

namespace ETLWorkerService.Extractors;

public class DatabaseExtractor : IExtractor
{
    private readonly string _connectionString;
    private readonly string _tableName;

    public DatabaseExtractor(string connectionString, string tableName = "FactSales")
    {
        _connectionString = connectionString;
        _tableName = tableName;
    }

    public async Task<IEnumerable<DataModel>> ExtractDataAsync()
    {
        var results = new List<DataModel>();

        try
        {
            using (var context = new SalesDataContext(_connectionString))
            {
                // Extraer de FactSales
                if (_tableName.Equals("FactSales", StringComparison.OrdinalIgnoreCase))
                {
                    var sales = await context.FactSales
                        .Take(1000) // Limitar para prueba
                        .ToListAsync();

                    results = sales.Select(s => new DataModel
                    {
                        Id = (int)s.SalesKey,
                        Name = $"Sale {s.SalesID}",
                        Value = $"Amount: {s.TotalAmount}, Profit: {s.ProfitAmount}"
                    }).ToList();
                }
                // Extraer de DimProduct
                else if (_tableName.Equals("DimProduct", StringComparison.OrdinalIgnoreCase))
                {
                    var products = await context.DimProduct
                        .Take(1000)
                        .ToListAsync();

                    results = products.Select(p => new DataModel
                    {
                        Id = p.ProductKey,
                        Name = p.Name,
                        Value = $"Category: {p.Category}, Price: {p.CurrentPrice}"
                    }).ToList();
                }
                // Extraer de DimCustomer
                else if (_tableName.Equals("DimCustomer", StringComparison.OrdinalIgnoreCase))
                {
                    var customers = await context.DimCustomer
                        .Take(1000)
                        .ToListAsync();

                    results = customers.Select(c => new DataModel
                    {
                        Id = c.CustomerKey,
                        Name = c.FullName ?? $"{c.FirstName} {c.LastName}",
                        Value = $"Email: {c.Email}, Country: {c.Country}"
                    }).ToList();
                }
            }
        }
        catch (Exception ex)
        {
            // Log error - en producción usar ILogger
            Console.WriteLine($"Error extracting from database: {ex.Message}");
            throw;
        }

        return results;
    }
}
