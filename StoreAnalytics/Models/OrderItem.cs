namespace OnlineShop.StoreAnalytics.Models;

/// <summary>
/// Одна строка заказа.
/// </summary>
/// <param name="ProductId">Номер товара.</param>
/// <param name="Quantity">Сколько штук купили.</param>
/// <param name="UnitPrice">Цена за штуку при покупке.</param>
public sealed record OrderItem(
    int ProductId,
    int Quantity,
    decimal UnitPrice);
