using ETLWorkerService.Interfaces;
using ETLWorkerService.Models;
using System.Net.Http;
using System.Text.Json;

namespace ETLWorkerService.Extractors;

public class ApiExtractor : IExtractor
{
    private readonly HttpClient _httpClient;
    private readonly string _apiUrl;

    public ApiExtractor(HttpClient httpClient, string apiUrl)
    {
        _httpClient = httpClient;
        _apiUrl = apiUrl;
    }

    public async Task<IEnumerable<DataModel>> ExtractDataAsync()
    {
        try
        {
            var response = await _httpClient.GetStringAsync(_apiUrl);
            
            // Deserializar como JsonDocument para manejar diferentes estructuras
            using var document = JsonDocument.Parse(response);
            var root = document.RootElement;

            var results = new List<DataModel>();

            // Si es un array
            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    var dataModel = ConvertToDataModel(item);
                    if (dataModel != null)
                    {
                        results.Add(dataModel);
                    }
                }
            }
            // Si es un objeto único
            else if (root.ValueKind == JsonValueKind.Object)
            {
                var dataModel = ConvertToDataModel(root);
                if (dataModel != null)
                {
                    results.Add(dataModel);
                }
            }

            return results;
        }
        catch (Exception ex)
        {
            // Log error - en producción usar ILogger
            Console.WriteLine($"Error extracting from API: {ex.Message}");
            return new List<DataModel>();
        }
    }

    private DataModel? ConvertToDataModel(JsonElement element)
    {
        try
        {
            // Intentar extraer ID y Name de diferentes formatos
            int id = 0;
            string name = string.Empty;
            string value = string.Empty;

            // Buscar campos comunes
            if (element.TryGetProperty("CustomerID", out var customerId))
                id = customerId.GetInt32();
            else if (element.TryGetProperty("ProductID", out var productId))
                id = productId.GetInt32();
            else if (element.TryGetProperty("OrderID", out var orderId))
                id = orderId.GetInt32();
            else if (element.TryGetProperty("Id", out var idProp))
                id = idProp.GetInt32();

            // Buscar nombre
            if (element.TryGetProperty("FirstName", out var firstName) && 
                element.TryGetProperty("LastName", out var lastName))
                name = $"{firstName.GetString()} {lastName.GetString()}";
            else if (element.TryGetProperty("ProductName", out var productName))
                name = productName.GetString() ?? string.Empty;
            else if (element.TryGetProperty("Name", out var nameProp))
                name = nameProp.GetString() ?? string.Empty;

            // Construir valor con propiedades relevantes
            var properties = new List<string>();
            if (element.TryGetProperty("Email", out var email))
                properties.Add($"Email: {email.GetString()}");
            if (element.TryGetProperty("Category", out var category))
                properties.Add($"Category: {category.GetString()}");
            if (element.TryGetProperty("Price", out var price))
                properties.Add($"Price: {price.GetDecimal()}");
            if (element.TryGetProperty("Status", out var status))
                properties.Add($"Status: {status.GetString()}");

            value = string.Join(", ", properties);

            if (id > 0 || !string.IsNullOrEmpty(name))
            {
                return new DataModel
                {
                    Id = id,
                    Name = name,
                    Value = value
                };
            }
        }
        catch
        {
            // Ignorar errores de conversión
        }

        return null;
    }
}
