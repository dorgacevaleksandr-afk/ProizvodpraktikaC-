namespace OnlineShop.Orders;

/// <summary>
/// Одна товарная позиция в заказе.
/// </summary>
public sealed class OrderItem
{
    /// <summary>
    /// Создает товарную позицию.
    /// </summary>
    public OrderItem(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    /// <summary>
    /// Название товара.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Цена за одну штуку.
    /// </summary>
    public decimal Price { get; }

    /// <summary>
    /// Сколько штук заказали.
    /// </summary>
    public int Quantity { get; }
}
