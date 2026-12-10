using System.Text;
using OnlineShop.Orders;

namespace OnlineShop;
internal class Program
{
    /// <summary>
    /// Ставка налога 20%
    /// </summary>
    private const decimal TaxRate = 0.2m;

    /// <summary>
    /// Счетчик уведомлений
    /// </summary>
    private static int s_notificationsCount;

    /// <summary>
    /// запускается программа
    /// </summary>
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var items = new List<OrderItem>
        {
            new("Клавиатура", 2500m, 1),
            new("Мышка", 1200m, 2),
            new("Наклейка", 50m, 5),
            new("Монитор", 15000m, 1)
        };

        var processor = new OrderProcessor();

        RunMainExample(processor, items);
        RunClosureExample(processor, items);
        RunMulticastExample();
        RunEventErrorExample(processor, items);
        RunValidationExample(processor);

        Console.WriteLine();
        Console.WriteLine(
            $"Всего уведомлений: {s_notificationsCount}");
    }

    /// <summary>
    /// Обычная обработка заказа, подписка и отписка
    /// </summary>
    private static void RunMainExample(
        OrderProcessor processor,
        List<OrderItem> items)
    {
        PrintTitle("1. Обычный заказ");

        // Подписываемся обычным методом
        processor.OrderProcessed += ShowNotification;

        // Лямбду кладем в переменную, иначе потом не отписаться
        EventHandler<OrderProcessedEventArgs> countHandler =
            (sender, e) => s_notificationsCount++;
        processor.OrderProcessed += countHandler;

        // Берем только товары дороже 100 рублей
        Predicate<OrderItem> isExpensive =
            item => item.Price > 100m;

        // Это static-лямбда, локальные переменные ей недоступны
        Func<decimal, decimal> addTax =
            static price => Math.Round(price * (1 + TaxRate), 2);

        ItemTotalCalculator calculator =
            static (item, price) => price * item.Quantity;

        var total = processor.Process(
            1,
            items,
            isExpensive,
            addTax,
            calculator,
            Console.WriteLine);

        Console.WriteLine($"Метод вернул: {total:F2} руб.");

        // Отписываемся, чтобы обработчики больше не вызывались
        processor.OrderProcessed -= ShowNotification;
        processor.OrderProcessed -= countHandler;
    }

    /// <summary>
    /// Показывает, как работает замыкание
    /// </summary>
    private static void RunClosureExample(
        OrderProcessor processor,
        List<OrderItem> items)
    {
        PrintTitle("2. Замыкание");

        var discount = 0.1m;
        Func<decimal, decimal> applyDiscount =
            price => price * (1 - discount);

        var firstTotal = processor.Process(
            2,
            items,
            static item => true,
            applyDiscount,
            static (item, price) => price * item.Quantity);

        // Меняем скидку, и лямбда это увидит
        discount = 0.5m;

        var secondTotal = processor.Process(
            3,
            items,
            static item => true,
            applyDiscount,
            static (item, price) => price * item.Quantity);

        Console.WriteLine($"Со скидкой 10%: {firstTotal:F2}");
        Console.WriteLine($"Со скидкой 50%: {secondTotal:F2}");
    }

    /// <summary>
    /// Мультикаст-делегат и ошибка у одного из подписчиков.
    /// </summary>
    private static void RunMulticastExample()
    {
        PrintTitle("3. Мультикаст-делегат");

        var journal = new List<string>();

        Action<string> writeToConsole =
            static message => Console.WriteLine(
                $"Консоль: {message}");

        Action<string> brokenLogger =
            static message =>
                throw new InvalidOperationException(
                    "Этот логгер сломан.");

        Action<string> writeToJournal =
            message => journal.Add(message);

        Action<string>? logChain = writeToConsole;
        logChain += brokenLogger;
        logChain += writeToJournal;
        foreach (var handler in logChain.GetInvocationList())
        {
            try
            {
                ((Action<string>)handler)("Проверка связи.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(
                    $"Поймали ошибку: {ex.Message}");
            }
        }

        Console.WriteLine($"Записей в журнале: {journal.Count}");

        logChain -= brokenLogger;
        Console.WriteLine("Сломанный логгер убрали.");
        logChain?.Invoke("Теперь все работает.");
        Console.WriteLine($"Записей в журнале: {journal.Count}");
    }

    /// <summary>
    /// Что будет, если подписчик события выбросит ошибку
    /// </summary>
    private static void RunEventErrorExample(
        OrderProcessor processor,
        List<OrderItem> items)
    {
        PrintTitle("4. Ошибка в подписчике события");

        EventHandler<OrderProcessedEventArgs> brokenHandler =
            static (sender, e) =>
                throw new InvalidOperationException(
                    "Не получилось отправить письмо.");

        processor.OrderProcessed += brokenHandler;
        processor.OrderProcessed += ShowNotification;

        try
        {
            processor.Process(
                4,
                items,
                static item => true,
                static price => price,
                static (item, price) => price * item.Quantity);
        }
        catch (InvalidOperationException ex)
        {
            // ShowNotification тут не сработает, потому что
            // цепочка оборвалась на сломанном обработчике
            Console.WriteLine($"Поймали ошибку: {ex.Message}");
        }
        finally
        {
            // Отписываемся в любом случае
            processor.OrderProcessed -= brokenHandler;
            processor.OrderProcessed -= ShowNotification;
        }
    }

    /// <summary>
    /// Проверяет, что неправильные данные не проходят
    /// </summary>
    private static void RunValidationExample(
        OrderProcessor processor)
    {
        PrintTitle("5. Неправильные данные");

        // Неверный номер заказа
        TryProcess(
            processor, 0, new OrderItem("Кабель", 300m, 1));

        // Отрицательная цена
        TryProcess(
            processor, 5, new OrderItem("Кабель", -1m, 1));

        // Нулевое количество
        TryProcess(
            processor, 6, new OrderItem("Кабель", 300m, 0));
    }

    /// <summary>
    /// обработка заказа из одного товара
    /// </summary>
    private static void TryProcess(
        OrderProcessor processor,
        int orderId,
        OrderItem item)
    {
        try
        {
            processor.Process(
                orderId,
                [item],
                static product => true,
                static price => price,
                static (product, price) =>
                    price * product.Quantity);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    /// <summary>
    /// информацию о заказе
    /// </summary>
    private static void ShowNotification(
        object? sender,
        OrderProcessedEventArgs e)
    {
        s_notificationsCount++;

        Console.WriteLine(
            $"Уведомление: заказ №{e.OrderId} готов. " +
            $"Позиций: {e.ProcessedItemsCount}, " +
            $"сумма: {e.Total:F2}, " +
            $"время: {e.ProcessedAt:HH:mm:ss}.");
    }

    /// <summary>
    /// заголовок
    /// </summary>
    private static void PrintTitle(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }
}
 
 