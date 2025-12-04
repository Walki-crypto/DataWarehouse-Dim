namespace ETLWorkerService.Models;

public class ETLConfiguration
{
    public CsvSourceConfig CsvSource { get; set; } = new();
    public CsvSourceConfig ProductSource { get; set; } = new();
    public DatabaseSourceConfig DatabaseSource { get; set; } = new();
    public ApiSourceConfig ApiSource { get; set; } = new();
    public StagingConfig Staging { get; set; } = new();
}

public class CsvSourceConfig
{
    public string FilePath { get; set; } = string.Empty;
}

public class DatabaseSourceConfig
{
    public string ConnectionString { get; set; } = string.Empty;
    public string TableName { get; set; } = "FactSales"; // FactSales, DimProduct, DimCustomer
}

public class ApiSourceConfig
{
    public string BaseUrl { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

public class StagingConfig
{
    public string OutputPath { get; set; } = "staging";
    public bool UseDatabaseStaging { get; set; } = false;
    public string DatabaseConnectionString { get; set; } = string.Empty;
}

