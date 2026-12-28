namespace dotnet_trendyol.Models;

public class Cart
{
    public int Id { get; set; }
    public int? CustomerId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public Product Product { get; set; } = null!;
}
