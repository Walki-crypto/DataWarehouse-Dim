using CsvHelper;
using ETLWorkerService.Interfaces;
using ETLWorkerService.Models;
using System.Globalization;

namespace ETLWorkerService.Extractors;

public class CsvExtractor : IExtractor
{
    private readonly string _filePath;

    public CsvExtractor(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<IEnumerable<DataModel>> ExtractDataAsync()
    {
        var records = new List<DataModel>();
        using (var reader = new StreamReader(_filePath))
        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
        {
            await foreach (var record in csv.GetRecordsAsync<DataModel>())
            {
                records.Add(record);
            }
        }
        return records;
    }
}
