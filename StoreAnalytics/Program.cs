using System.Text;
using OnlineShop.StoreAnalytics.Data;
using OnlineShop.StoreAnalytics.Models;
using OnlineShop.StoreAnalytics.Services;

namespace OnlineShop.StoreAnalytics;

/// <summary>
/// Главный класс, тут только вывод в консоль.
/// </summary>
internal class Program
{
    /// <summary>
    /// Отсюда запускается программа.
    /// </summary>
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var categories = TestDataFactory.CreateCategories();
        var suppliers = TestDataFactory.CreateSuppliers();
        var products = TestDataFactory.CreateProducts();
        var orders = TestDataFactory.CreateOrders();

        // Первая страница без фильтров по цене и названию.
        var report = StoreAnalyticsService.BuildReport(
            categories, suppliers, products, orders,
            null, null, null, null, 1, 5);

        PrintSummary(report);
        PrintCatalog("Каталог, страница 1", report.CatalogPage);

        var secondPage = StoreAnalyticsService.BuildReport(
            categories, suppliers, products, orders,
            null, null, null, null, 2, 5);

        PrintCatalog(
            "Каталог, страница 2",
            secondPage.CatalogPage);

        // Поиск по слову, цене и категории сразу.
        var searchResult = StoreAnalyticsService.BuildReport(
            categories, suppliers, products, orders,
            500m, 5000m, 1, "мышь", 1, 10);

        PrintCatalog(
            "Поиск \"мышь\" от 500 до 5000",
            searchResult.CatalogPage);

        PrintCategories(report.Categories);
        PrintTopProducts(report.TopSellingProducts);
        PrintPriceRanges(
            StoreAnalyticsService.BuildPriceRangeReports(
                categories, products));

        ShowSingleElements(categories, products);
        ShowDeferredExecution(products);
        ShowQueryableAndEnumerable(products);
        ShowValidation(categories, suppliers, products, orders);
    }

    /// <summary>
    /// Печатает общие показатели.
    /// </summary>
    private static void PrintSummary(StoreAnalyticsReport report)
    {
        PrintTitle("Общие показатели");

        Console.WriteLine(
            $"Всего товаров: {report.TotalProducts}");
        Console.WriteLine(
            $"Активных: {report.ActiveProducts}");
        Console.WriteLine(
            $"Закончились: {report.OutOfStockProducts}");
        Console.WriteLine(
            $"Стоимость склада: {report.TotalStockValue:F2}");
        Console.WriteLine(
            "Средняя цена активных: " +
            $"{FormatPrice(report.AverageActiveProductPrice)}");
    }

    /// <summary>
    /// Печатает товары каталога.
    /// </summary>
    private static void PrintCatalog(
        string title,
        IReadOnlyList<ProductCatalogItem> items)
    {
        PrintTitle(title);

        if (!items.Any())
        {
            Console.WriteLine("Ничего не нашлось.");
        }

        foreach (var item in items)
        {
            Console.WriteLine(
                $"{item.Id}. {item.Name} ({item.CategoryName})");
            Console.WriteLine(
                $"   Поставщик: {item.SupplierName}. " +
                $"{item.StockStatus}.");
            Console.WriteLine(
                $"   Цена: {item.Price:F2}, " +
                $"с НДС: {item.PriceWithTax:F2}");
        }
    }

    /// <summary>
    /// Печатает отчет по категориям.
    /// </summary>
    private static void PrintCategories(
        IReadOnlyList<CategoryStockReport> reports)
    {
        PrintTitle("Отчет по категориям");

        foreach (var report in reports)
        {
            Console.WriteLine(report.CategoryName);
            Console.WriteLine(
                $"   Товаров: {report.ProductCount}, " +
                $"активных: {report.ActiveProductCount}, " +
                $"в наличии: {report.InStockProductCount}");
            Console.WriteLine(
                $"   Остаток: {report.TotalStockQuantity}, " +
                $"на сумму: {report.TotalStockValue:F2}");
            Console.WriteLine(
                "   Цены (средняя, мин, макс): " +
                $"{FormatPrice(report.AveragePrice)}; " +
                $"{FormatPrice(report.MinPrice)}; " +
                $"{FormatPrice(report.MaxPrice)}");
        }
    }

    /// <summary>
    /// Печатает топ продаж.
    /// </summary>
    private static void PrintTopProducts(
        IReadOnlyList<ProductSalesReport> reports)
    {
        PrintTitle("Топ-5 продаж");

        foreach (var report in reports)
        {
            Console.WriteLine(
                $"{report.ProductId}. {report.ProductName}");
            Console.WriteLine(
                $"   Штук: {report.TotalQuantity}, " +
                $"заказов: {report.OrdersCount}, " +
                $"выручка: {report.Revenue:F2}");
        }
    }

    /// <summary>
    /// Печатает группы по категориям и ценам.
    /// </summary>
    private static void PrintPriceRanges(
        IReadOnlyList<PriceRangeReport> reports)
    {
        PrintTitle("Группы по категории и цене");

        foreach (var report in reports)
        {
            var names = string.Join(", ", report.ProductNames);

            Console.WriteLine(
                $"{report.CategoryName}, " +
                $"от {report.LowerBound:F0}: {names}");
        }
    }

    /// <summary>
    /// Показывает First, FirstOrDefault и Single.
    /// </summary>
    private static void ShowSingleElements(
        List<Category> categories,
        List<Product> products)
    {
        PrintTitle("Поиск одного элемента");

        // FirstOrDefault вернет null, если ничего не нашел.
        // Товаров дороже 100000 у нас нет, значит будет null.
        var veryExpensive = products.FirstOrDefault(
            product => product.Price > 100_000m);

        Console.WriteLine(
            "Дороже 100000: " +
            $"{veryExpensive?.Name ?? "не найдено"}");

        // First берет первое совпадение или падает с ошибкой.
        // Тут найдется "Монитор 24 дюйма".
        var firstExpensive = products.First(
            product => product.Price > 10_000m);

        Console.WriteLine(
            $"Первый дороже 10000: {firstExpensive.Name}");

        // Single ждет ровно одно совпадение, а Id уникальный.
        // Результат: категория "Периферия".
        var category = categories.Single(item => item.Id == 1);

        Console.WriteLine($"Категория с Id 1: {category.Name}");
    }

    /// <summary>
    /// Разница между отложенным запросом и снимком.
    /// </summary>
    private static void ShowDeferredExecution(
        List<Product> products)
    {
        PrintTitle("Отложенное выполнение");

        // Делаем копию, чтобы не портить исходный список.
        var copy = new List<Product>(products);

        // Тут запрос только описан и еще не выполнялся.
        var query = copy
            .Where(product => product.Price > 10_000m);

        // ToList выполняет запрос сразу и запоминает результат.
        var snapshot = query.ToList();

        copy.Add(new Product(
            100, "Проектор", 2, null, 40_000m, 2, true,
            new DateTime(2026, 1, 15)));

        // Запрос выполнится заново и увидит новый товар.
        Console.WriteLine($"Запрос: {query.Count()}");

        // В снимке все осталось как было.
        Console.WriteLine($"Снимок: {snapshot.Count}");
    }

    /// <summary>
    /// Пример работы с AsQueryable и AsEnumerable.
    /// </summary>
    private static void ShowQueryableAndEnumerable(
        List<Product> products)
    {
        PrintTitle("IQueryable и IEnumerable");

        // AsQueryable дает IQueryable, где лямбда хранится как
        // дерево выражения. Но список остается в памяти, никакой
        // базы и SQL тут не появляется.
        IQueryable<Product> query = products
            .AsQueryable()
            .Where(product => product.Price > 10_000m);

        Console.WriteLine($"Выражение: {query.Expression}");
        Console.WriteLine($"Найдено: {query.Count()}");

        // После AsEnumerable дальше идет обычный LINQ в памяти,
        // поэтому можно вызывать свой метод. Сам по себе он
        // ничего не загружает и список не создает. С базой его
        // ставят после фильтров, иначе придет много лишнего.
        IEnumerable<string> names = query
            .AsEnumerable()
            .Where(product => IsLongName(product))
            .Select(product => product.Name);

        Console.WriteLine(
            $"С длинным названием: {string.Join(", ", names)}");
    }

    /// <summary>
    /// Свое правило, которое база данных не поняла бы.
    /// </summary>
    private static bool IsLongName(Product product)
    {
        return product.Name.Length > 15;
    }

    /// <summary>
    /// Проверяет, что на плохие аргументы есть ошибки.
    /// </summary>
    private static void ShowValidation(
        List<Category> categories,
        List<Supplier> suppliers,
        List<Product> products,
        List<Order> orders)
    {
        PrintTitle("Проверка ошибок");

        // Неверный номер страницы.
        TryBuild(() => StoreAnalyticsService.BuildReport(
            categories, suppliers, products, orders,
            null, null, null, null, 0, 5));

        // Минимальная цена больше максимальной.
        TryBuild(() => StoreAnalyticsService.BuildReport(
            categories, suppliers, products, orders,
            100m, 10m, null, null, 1, 5));

        // Товар с отрицательной ценой.
        List<Product> badProducts =
        [
            products[0] with { Price = -1m }
        ];

        TryBuild(() => StoreAnalyticsService.BuildReport(
            categories, suppliers, badProducts, orders,
            null, null, null, null, 1, 5));

        // Строка заказа с нулевым количеством.
        List<Order> badOrders =
        [
            orders[0] with
            {
                Items = [new OrderItem(1, 0, 100m)]
            }
        ];

        TryBuild(() => StoreAnalyticsService.BuildReport(
            categories, suppliers, products, badOrders,
            null, null, null, null, 1, 5));
    }

    /// <summary>
    /// Запускает построение отчета и ловит ошибку аргументов.
    /// </summary>
    private static void TryBuild(
        Func<StoreAnalyticsReport> build)
    {
        try
        {
            build();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    /// <summary>
    /// Пишет цену или прочерк, если ее нет.
    /// </summary>
    private static string FormatPrice(decimal? price)
    {
        return price?.ToString("F2") ?? "-";
    }

    /// <summary>
    /// Печатает заголовок раздела.
    /// </summary>
    private static void PrintTitle(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }
}
 
 