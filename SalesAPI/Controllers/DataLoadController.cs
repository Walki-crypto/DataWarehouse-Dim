using Microsoft.AspNetCore.Mvc;
using SalesAPI.Services;

namespace SalesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DataLoadController : ControllerBase
{
    private readonly CsvDataLoader _csvLoader;
    private readonly ILogger<DataLoadController> _logger;

    public DataLoadController(CsvDataLoader csvLoader, ILogger<DataLoadController> logger)
    {
        _csvLoader = csvLoader;
        _logger = logger;
    }

    /// <summary>
    /// Load all CSV data (customers, products, orders, order_details) into the database.
    /// </summary>
    [HttpPost("load-all")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> LoadAllData([FromQuery] string? basePath = null)
    {
        try
        {
            // Si no se proporciona basePath, usar el directorio actual
            basePath ??= Directory.GetCurrentDirectory();
            
            // Buscar archivos CSV en el directorio padre si no están en el actual
            if (!System.IO.File.Exists(Path.Combine(basePath, "customers.csv")))
            {
                var parentPath = Directory.GetParent(basePath)?.FullName;
                if (parentPath != null && System.IO.File.Exists(Path.Combine(parentPath, "customers.csv")))
                {
                    basePath = parentPath;
                }
            }

            await _csvLoader.LoadAllDataAsync(basePath);

            return Ok(new { message = "Data loaded successfully", basePath });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading data from CSV");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Load customers CSV into the database.
    /// </summary>
    [HttpPost("load-customers")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> LoadCustomers([FromQuery] string? filePath = null)
    {
        try
        {
            filePath ??= Path.Combine(Directory.GetCurrentDirectory(), "customers.csv");
            await _csvLoader.LoadCustomersAsync(filePath);
            return Ok(new { message = "Customers loaded successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading customers");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Load products CSV into the database.
    /// </summary>
    [HttpPost("load-products")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> LoadProducts([FromQuery] string? filePath = null)
    {
        try
        {
            filePath ??= Path.Combine(Directory.GetCurrentDirectory(), "products.csv");
            await _csvLoader.LoadProductsAsync(filePath);
            return Ok(new { message = "Products loaded successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading products");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}

