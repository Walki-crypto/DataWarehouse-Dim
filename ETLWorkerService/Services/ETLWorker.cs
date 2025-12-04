using ETLWorkerService.Interfaces;
using ETLWorkerService.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

using Microsoft.Extensions.DependencyInjection;

namespace ETLWorkerService.Services;

public class ETLWorker : BackgroundService
{
    private readonly ILogger<ETLWorker> _logger;
    private readonly IEnumerable<IExtractor> _extractors;
    private readonly StagingService _stagingService;
    private readonly Dictionary<IExtractor, string> _extractorNames;
    private readonly IServiceScopeFactory _scopeFactory;

    public ETLWorker(
        ILogger<ETLWorker> logger, 
        IEnumerable<IExtractor> extractors,
        StagingService stagingService,
        Dictionary<IExtractor, string> extractorNames,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _extractors = extractors;
        _stagingService = stagingService;
        _extractorNames = extractorNames;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting ETL process.");

        Stopwatch stopwatch = Stopwatch.StartNew();

        // Ejecutar extractores en paralelo para mejorar rendimiento
        var extractionTasks = _extractors.Select(async extractor =>
        {
            try
            {
                var extractorName = _extractorNames.GetValueOrDefault(extractor, "Unknown");
                _logger.LogInformation($"Starting extraction from {extractorName}");

                var extractorStopwatch = Stopwatch.StartNew();
                var data = await extractor.ExtractDataAsync();
                extractorStopwatch.Stop();

                _logger.LogInformation($"Extracted {data.Count()} records from {extractorName} in {extractorStopwatch.ElapsedMilliseconds} ms");

                // Guardar datos en staging
                if (data.Any())
                {
                    await _stagingService.SaveToFileAsync(data, extractorName, stoppingToken);
                    // await _stagingService.SaveToDatabaseAsync(data, $"Staging_{extractorName}", stoppingToken);

                    // Transformar y Cargar en DW_Sales
                    if (data.First() is CustomerCsvModel)
                    {
                        using (var scope = _scopeFactory.CreateScope())
                        {
                            var context = scope.ServiceProvider.GetRequiredService<SalesDataContext>();
                            var customers = data.Cast<CustomerCsvModel>().Select(c => new Customer
                            {
                                CustomerID = c.CustomerID,
                                FirstName = c.FirstName,
                                LastName = c.LastName,
                                FullName = $"{c.FirstName} {c.LastName}",
                                Email = c.Email,
                                Phone = c.Phone,
                                City = c.City,
                                Country = c.Country,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });

                            await context.DimCustomer.AddRangeAsync(customers, stoppingToken);
                            await context.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"Loaded {customers.Count()} customers into DimCustomer");
                        }
                    }
                    else if (data.First() is ProductCsvModel)
                    {
                        using (var scope = _scopeFactory.CreateScope())
                        {
                            var context = scope.ServiceProvider.GetRequiredService<SalesDataContext>();
                            var products = data.Cast<ProductCsvModel>().Select(p => new Product
                            {
                                ProductID = p.ProductID,
                                SKU = p.ProductID,
                                Name = p.ProductName,
                                Category = p.Category,
                                CurrentPrice = p.Price,
                                RetailPrice = p.Price,
                                StandardCost = p.Price * 0.7m, // Assuming 30% markup
                                Status = p.Stock > 0 ? "Active" : "Out of Stock",
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });

                            await context.DimProduct.AddRangeAsync(products, stoppingToken);
                            await context.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation($"Loaded {products.Count()} products into DimProduct");
                        }
                    }
                }

                return new { Extractor = extractorName, Count = data.Count(), Time = extractorStopwatch.ElapsedMilliseconds };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error extracting data from {_extractorNames.GetValueOrDefault(extractor, "Unknown")}");
                throw;
            }
        });

        // Esperar a que todas las extracciones se completen en paralelo
        var results = await Task.WhenAll(extractionTasks);

        stopwatch.Stop();
        
        var totalRecords = results.Sum(r => r.Count);
        Console.WriteLine($"Tiempo de extracción total: {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Total de registros extraídos: {totalRecords}");
        
        _logger.LogInformation($"ETL process completed. Total time: {stopwatch.ElapsedMilliseconds} ms, Total records: {totalRecords}");
        
        foreach (var result in results)
        {
            _logger.LogInformation($"  - {result.Extractor}: {result.Count} records in {result.Time} ms");
        }
    }
}
