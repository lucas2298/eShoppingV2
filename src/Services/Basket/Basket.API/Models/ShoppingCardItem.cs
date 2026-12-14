namespace Basket.API.Models;

public class ShoppingCartItem
{
    public int Quantity { get; set; } = 0;

    public string? Color { get; set; }

    public decimal Price { get; set; } = 0m;

    public Guid ProductId { get; set; } = Guid.NewGuid();

    public string? ProductName { get; set; }
}