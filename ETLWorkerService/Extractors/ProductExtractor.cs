using CsvHelper;
using ETLWorkerService.Interfaces;
using ETLWorkerService.Models;
using System.Globalization;

namespace ETLWorkerService.Extractors;

public class ProductExtractor : IExtractor
{
    private readonly string _filePath;

    public ProductExtractor(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<IEnumerable<object>> ExtractDataAsync()
    {
        var records = new List<object>();
        using (var reader = new StreamReader(_filePath))
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            await foreach (var record in csv.GetRecordsAsync<ProductCsvModel>())
            {
                records.Add(record);
            }
        }
        return records;
    }
}
