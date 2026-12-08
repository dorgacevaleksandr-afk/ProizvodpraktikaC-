namespace OnlineShop.Orders;
public sealed class OrderProcessor
{
    /// <summary>
    /// Событие срабатывает, когда заказ успешно обработан
    /// </summary>
    public event EventHandler<OrderProcessedEventArgs>?
        OrderProcessed;

    /// <summary>
    /// Обрабатывает заказ и считает итоговую сумму
    /// </summary>
    /// <returns>Итоговая стоимость заказа.</returns>
    public decimal Process(
        int orderId,
        IEnumerable<OrderItem> items,
        Predicate<OrderItem> shouldProcess,
        Func<decimal, decimal> transformPrice,
        ItemTotalCalculator calculateItemTotal,
        Action<string>? log = null)
    {
        // проверяем, что нам не передали ерунду
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(shouldProcess);
        ArgumentNullException.ThrowIfNull(transformPrice);
        ArgumentNullException.ThrowIfNull(calculateItemTotal);

        if (orderId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(orderId),
                "Номер заказа должен быть больше нуля.");
        }

        log?.Invoke($"Начали обрабатывать заказ №{orderId}.");

        decimal total = 0;
        var processedItemsCount = 0;

        // Идем по товарам по очереди
        foreach (var item in items)
        {
            // Проверяем сам товар до всех расчетов
            ValidateItem(item);

            // Если предикат сказал false, то товар пропускаем
            if (!shouldProcess(item))
            {
                log?.Invoke($"Товар \"{item.Name}\" исключен.");
                continue;
            }

            // Тут может быть скидка, налог или округление
            var newPrice = transformPrice(item.Price);
            log?.Invoke(
                $"Цена \"{item.Name}\": " +
                $"{item.Price:F2} -> {newPrice:F2}.");

            // Считаем позицию нашим делегатом
            var itemTotal = calculateItemTotal(item, newPrice);
            log?.Invoke(
                $"Стоимость \"{item.Name}\": {itemTotal:F2}.");

            total += itemTotal;
            processedItemsCount++;
        }

        log?.Invoke(
            $"Закончили заказ №{orderId}. Итого: {total:F2}.");

        // Сюда доходим, только если не было ошибок
        var eventArgs = new OrderProcessedEventArgs(
            orderId,
            total,
            processedItemsCount,
            DateTimeOffset.Now);

        OnOrderProcessed(eventArgs);

        return total;
    }

    /// <summary>
    /// Проверяет, что с товаром все нормально
    /// </summary>
    private static void ValidateItem(OrderItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (item.Price < 0)
        {
            throw new ArgumentException(
                $"У товара \"{item.Name}\" цена меньше нуля.",
                nameof(item));
        }

        if (item.Quantity <= 0)
        {
            throw new ArgumentException(
                $"У товара \"{item.Name}\" неверное количество.",
                nameof(item));
        }
    }

    /// <summary>
    /// Вызывает событие и оповещает всех подписчиков
    /// </summary>
    private void OnOrderProcessed(OrderProcessedEventArgs e)
    {
        OrderProcessed?.Invoke(this, e);
    }
}
