namespace OnlineShop.StoreAnalytics.Models;

/// <summary>
/// Заказ покупателя.
/// </summary>
/// <param name="Id">Номер заказа.</param>
/// <param name="CustomerId">Номер покупателя.</param>
/// <param name="CreatedAt">Дата заказа.</param>
/// <param name="Items">Строки заказа.</param>
public sealed record Order(
    int Id,
    int CustomerId,
    DateTime CreatedAt,
    IReadOnlyList<OrderItem> Items);
