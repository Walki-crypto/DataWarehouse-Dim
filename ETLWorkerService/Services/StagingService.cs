using ETLWorkerService.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ETLWorkerService.Services;

public class StagingService
{
    private readonly ILogger<StagingService> _logger;
    private readonly StagingConfig _config;

    public StagingService(ILogger<StagingService> logger, StagingConfig config)
    {
        _logger = logger;
        _config = config;
        
        // Crear directorio de staging si no existe
        if (!Directory.Exists(_config.OutputPath))
        {
            Directory.CreateDirectory(_config.OutputPath);
            _logger.LogInformation($"Created staging directory: {_config.OutputPath}");
        }
    }

    public async Task SaveToFileAsync<T>(IEnumerable<T> data, string sourceName, CancellationToken cancellationToken = default)
    {
        try
        {
            var timestamp = DateTimeOffset.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = $"{sourceName}_{timestamp}.json";
            var filePath = Path.Combine(_config.OutputPath, fileName);

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });

            await File.WriteAllTextAsync(filePath, json, cancellationToken);
            
            _logger.LogInformation($"Saved {data.Count()} records from {sourceName} to {filePath}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error saving data from {sourceName} to file");
            throw;
        }
    }

    public async Task SaveToDatabaseAsync<T>(IEnumerable<T> data, string tableName, CancellationToken cancellationToken = default)
    {
        if (!_config.UseDatabaseStaging)
        {
            _logger.LogWarning("Database staging is disabled. Skipping database save.");
            return;
        }

        try
        {
            // TODO: Implementar guardado en base de datos staging
            // Por ahora solo logueamos
            _logger.LogInformation($"Would save {data.Count()} records to staging table {tableName}");
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error saving data to staging table {tableName}");
            throw;
        }
    }
}

