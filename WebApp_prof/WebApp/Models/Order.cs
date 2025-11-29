namespace WebApp.Models;

public class Order
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int PartnerId { get; set; }
    public DateTime DateOrder { get; set; }
    public double AmountTotal { get; set; }
    public string State { get; set; } = string.Empty;
}
