namespace storage.Models;

public class CatSummary
{
    public string Category { get; set; } = "";
    public int ItemsCount { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalValue { get; set; }
}