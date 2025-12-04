namespace ETLWorkerService.Models;

public class ProductCsvModel
{
    public string ProductID { get; set; }
    public string ProductName { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
