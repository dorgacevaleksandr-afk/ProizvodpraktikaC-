namespace OnlineShop.Orders;

/// <summary>
/// Наш собственный делегат для подсчета стоимости одной позиции.
/// </summary>
public delegate decimal ItemTotalCalculator(
    OrderItem item,
    decimal transformedUnitPrice);
