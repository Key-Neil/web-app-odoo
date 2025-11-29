namespace WebApp.Models;

public class CreateOrderRequest
{
    public string Url { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public double Quantity { get; set; }
    public int PartnerId { get; set; }
}
