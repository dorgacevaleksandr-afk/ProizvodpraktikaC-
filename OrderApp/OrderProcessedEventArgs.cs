namespace OnlineShop.Orders;

/// <summary>
/// Данные, которые получают подписчики после обработки заказа.
/// </summary>
public sealed class OrderProcessedEventArgs : EventArgs
{
    /// <summary>
    /// Запоминает информацию об обработанном заказе.
    /// </summary>
    public OrderProcessedEventArgs(
        int orderId,
        decimal total,
        int processedItemsCount,
        DateTimeOffset processedAt)
    {
        OrderId = orderId;
        Total = total;
        ProcessedItemsCount = processedItemsCount;
        ProcessedAt = processedAt;
    }

    /// <summary>
    /// Номер заказа.
    /// </summary>
    public int OrderId { get; }

    /// <summary>
    /// Итоговая сумма.
    /// </summary>
    public decimal Total { get; }

    /// <summary>
    /// Сколько позиций попало в расчет.
    /// </summary>
    public int ProcessedItemsCount { get; }

    /// <summary>
    /// Когда обработали заказ.
    /// </summary>
    public DateTimeOffset ProcessedAt { get; }
}
