namespace WebApp.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? DefaultCode { get; set; }
    public double ListPrice { get; set; }
    public double QtyAvailable { get; set; }
    public object? CategId { get; set; }
    public int? MaxGuests { get; set; }
}
