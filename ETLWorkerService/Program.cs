using ETLWorkerService.Extractors;
using ETLWorkerService.Interfaces;
using ETLWorkerService.Models;
using ETLWorkerService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ETLWorkerService;

public class Program
{
    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((hostContext, services) =>
            {
                // Obtener configuración
                var configuration = hostContext.Configuration;
                var etlConfig = configuration.GetSection("ETLConfiguration").Get<ETLConfiguration>() 
                    ?? throw new InvalidOperationException("ETLConfiguration section not found in appsettings.json");

                // Registrar configuración
                services.Configure<ETLConfiguration>(configuration.GetSection("ETLConfiguration"));
                services.AddSingleton(etlConfig);
                services.AddSingleton(etlConfig.Staging);

                // Registrar HttpClient para ApiExtractor
                services.AddHttpClient();

                // Registrar StagingService
                services.AddSingleton<StagingService>();

                // Registrar SalesDataContext
                var dwConnectionString = configuration.GetConnectionString("DataWarehouse");
                services.AddScoped<SalesDataContext>(sp => new SalesDataContext(dwConnectionString));

                // Registrar extractores usando factory pattern
                services.AddSingleton<IEnumerable<IExtractor>>(sp =>
                {
                    var extractors = new List<IExtractor>();

                    // Customer Extractor
                    var customerExtractor = new CustomerExtractor(etlConfig.CsvSource.FilePath);
                    extractors.Add(customerExtractor);

                    // Product Extractor
                    var productExtractor = new ProductExtractor(etlConfig.ProductSource.FilePath);
                    extractors.Add(productExtractor);

                    // Database Extractor
                    var dbExtractor = new DatabaseExtractor(
                        etlConfig.DatabaseSource.ConnectionString,
                        etlConfig.DatabaseSource.TableName);
                    extractors.Add(dbExtractor);

                    // API Extractor
                    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
                    var httpClient = httpClientFactory.CreateClient();
                    var apiUrl = $"{etlConfig.ApiSource.BaseUrl}{etlConfig.ApiSource.Endpoint}";
                    
                    // Agregar API Key si está configurado
                    if (!string.IsNullOrEmpty(etlConfig.ApiSource.ApiKey))
                    {
                        httpClient.DefaultRequestHeaders.Add("X-API-Key", etlConfig.ApiSource.ApiKey);
                    }

                    var apiExtractor = new ApiExtractor(httpClient, apiUrl);
                    extractors.Add(apiExtractor);

                    return extractors;
                });

                // Registrar diccionario de nombres de extractores
                services.AddSingleton<Dictionary<IExtractor, string>>(sp =>
                {
                    var extractors = sp.GetRequiredService<IEnumerable<IExtractor>>().ToList();
                    var extractorNames = new Dictionary<IExtractor, string>();

                    foreach (var extractor in extractors)
                    {
                        var name = extractor switch
                        {
                            CustomerExtractor => "Customer",
                            ProductExtractor => "Product",
                            DatabaseExtractor db => $"Database_{etlConfig.DatabaseSource.TableName}",
                            ApiExtractor => "API",
                            _ => "Unknown"
                        };
                        extractorNames[extractor] = name;
                    }

                    return extractorNames;
                });

                // Registrar Worker Service
                services.AddHostedService<ETLWorker>();
            });

    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }
}
