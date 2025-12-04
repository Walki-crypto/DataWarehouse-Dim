using ETLWorkerService.Models;

namespace ETLWorkerService.Interfaces;

public interface IExtractor
{
    Task<IEnumerable<object>> ExtractDataAsync();
}

