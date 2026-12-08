using OnlineShop.StoreAnalytics.Models;

namespace OnlineShop.StoreAnalytics.Services;

/// <summary>
/// Тут собраны все расчеты для отчетов.
/// </summary>
public static class StoreAnalyticsService
{
    /// <summary>
    /// Множитель для цены с НДС 20%.
    /// </summary>
    private const decimal TaxMultiplier = 1.2m;

    /// <summary>
    /// Шаг ценового диапазона.
    /// </summary>
    private const decimal PriceRangeStep = 500m;

    /// <summary>
    /// Сколько товаров берем в топ продаж.
    /// </summary>
    private const int TopProductsCount = 5;

    /// <summary>
    /// Название, если категорию не нашли.
    /// </summary>
    private const string UnknownCategory =
        "Неизвестная категория";

    /// <summary>
    /// Название, если у товара нет поставщика.
    /// </summary>
    private const string NoSupplier = "Не указан";

    /// <summary>
    /// Проверяет данные и собирает весь отчет.
    /// </summary>
    /// <returns>Готовый отчет по магазину.</returns>
    public static StoreAnalyticsReport BuildReport(
        IEnumerable<Category> categories,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products,
        IEnumerable<Order> orders,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        string? searchText,
        int pageNumber,
        int pageSize)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(suppliers);
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(orders);

        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber),
                "Номер страницы должен быть от 1.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize),
                "Размер страницы должен быть от 1.");
        }

        // Если одна из цен null, то условие будет false.
        if (minPrice > maxPrice)
        {
            throw new ArgumentException(
                "Минимальная цена больше максимальной.",
                nameof(minPrice));
        }

        // Данные проверяем до того, как строить отчет.
        ValidateProducts(products);
        ValidateOrders(orders);

        var catalogPage = BuildCatalogPage(
            categories,
            suppliers,
            products,
            minPrice,
            maxPrice,
            categoryId,
            searchText,
            pageNumber,
            pageSize);

        // Any отвечает, есть ли хоть один товар с остатком 0.
        // На наших тестовых данных результат true.
        var hasOutOfStock = products.Any(
            product => product.StockQuantity == 0);

        // Считаем их, только если такие вообще есть.
        var outOfStockCount = hasOutOfStock
            ? products.Count(
                product => product.StockQuantity == 0)
            : 0;

        // Приводим к decimal?, чтобы на пустом списке
        // получить null, а не ошибку.
        var averageActivePrice = products
            .Where(product => product.IsActive)
            .Select(product => (decimal?)product.Price)
            .Average();

        // Общие показатели считаем по всем товарам,
        // фильтры каталога на них не влияют.
        return new StoreAnalyticsReport(
            products.Count(),
            products.Count(product => product.IsActive),
            outOfStockCount,
            products.Sum(product =>
                product.Price * product.StockQuantity),
            averageActivePrice,
            catalogPage,
            BuildCategoryReports(categories, products),
            BuildTopSellingProducts(products, orders));
    }

    /// <summary>
    /// Делит товары на группы по категории и цене.
    /// </summary>
    /// <returns>Список групп.</returns>
    public static IReadOnlyList<PriceRangeReport>
        BuildPriceRangeReports(
            IEnumerable<Category> categories,
            IEnumerable<Product> products)
    {
        ArgumentNullException.ThrowIfNull(categories);
        ArgumentNullException.ThrowIfNull(products);

        // Ключ группы состоит сразу из двух значений.
        return products
            .GroupBy(product => new
            {
                product.CategoryId,
                LowerBound = decimal.Floor(
                    product.Price / PriceRangeStep)
                    * PriceRangeStep
            })
            .Select(group => new PriceRangeReport(
                categories
                    .FirstOrDefault(category =>
                        category.Id == group.Key.CategoryId)
                    ?.Name ?? UnknownCategory,
                group.Key.LowerBound,
                group
                    .Select(product => product.Name)
                    .OrderBy(name => name)
                    .ToList()))
            .OrderBy(report => report.CategoryName)
            .ThenBy(report => report.LowerBound)
            .ToList();
    }

    /// <summary>
    /// Проверяет, что у товаров нормальные цены и остатки.
    /// </summary>
    private static void ValidateProducts(
        IEnumerable<Product> products)
    {
        // All проверяет, что все цены не меньше нуля.
        // На наших тестовых данных результат true.
        var allPricesValid = products.All(
            product => product.Price >= 0);

        if (!allPricesValid)
        {
            throw new ArgumentException(
                "Есть товар с отрицательной ценой.",
                nameof(products));
        }

        if (products.Any(product => product.StockQuantity < 0))
        {
            throw new ArgumentException(
                "Есть товар с отрицательным остатком.",
                nameof(products));
        }
    }

    /// <summary>
    /// Проверяет строки всех заказов.
    /// </summary>
    private static void ValidateOrders(IEnumerable<Order> orders)
    {
        var hasBadItem = orders
            .SelectMany(order => order.Items)
            .Any(item =>
                (item.Quantity <= 0) || (item.UnitPrice < 0));

        if (hasBadItem)
        {
            throw new ArgumentException(
                "В заказе неверное количество или цена.",
                nameof(orders));
        }
    }

    /// <summary>
    /// Фильтрует товары и отдает одну страницу каталога.
    /// </summary>
    private static List<ProductCatalogItem> BuildCatalogPage(
        IEnumerable<Category> categories,
        IEnumerable<Supplier> suppliers,
        IEnumerable<Product> products,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        string? searchText,
        int pageNumber,
        int pageSize)
    {
        // Пока это только запрос, ничего еще не считается.
        IEnumerable<Product> filteredProducts = products;

        filteredProducts = filteredProducts
            .Where(product => product.IsActive);

        if (minPrice.HasValue)
        {
            filteredProducts = filteredProducts
                .Where(item => item.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            filteredProducts = filteredProducts
                .Where(item => item.Price <= maxPrice.Value);
        }

        if (categoryId.HasValue)
        {
            filteredProducts = filteredProducts.Where(
                item => item.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            // Большие и маленькие буквы тут не важны.
            filteredProducts = filteredProducts.Where(
                product => product.Name.Contains(
                    searchText,
                    StringComparison.OrdinalIgnoreCase));
        }

        filteredProducts = filteredProducts
            .Where(product => product.StockQuantity > 0);

        // Этот блок написан через query syntax.
        // Связка into и DefaultIfEmpty дает левое соединение,
        // поэтому товар не пропадет без пары.
        var catalog =
            from product in filteredProducts
            join category in categories
                on product.CategoryId equals category.Id
                into categoryGroup
            from category in categoryGroup.DefaultIfEmpty()
            join supplier in suppliers
                on product.SupplierId equals (int?)supplier.Id
                into supplierGroup
            from supplier in supplierGroup.DefaultIfEmpty()
            select new ProductCatalogItem(
                product.Id,
                product.Name,
                category?.Name ?? UnknownCategory,
                supplier?.Name ?? NoSupplier,
                product.Price,
                decimal.Round(
                    product.Price * TaxMultiplier,
                    2,
                    MidpointRounding.AwayFromZero),
                GetStockStatus(product.StockQuantity),
                product.IsActive);

        // Считаем в long, чтобы большое число не переполнилось.
        var offset = (long)(pageNumber - 1) * pageSize;

        if (offset > int.MaxValue)
        {
            return [];
        }

        // OrderBy нужен перед Skip и Take, потому что без него
        // порядок не гарантирован и на страницах могут быть
        // повторы или пропуски.
        // ThenBy по Id нужен, когда цена и название совпали.
        // Id уникальный, поэтому порядок всегда один и тот же.
        // Если сделать ToList до фильтров, сортировки и страниц,
        // то в памяти появится лишняя копия всех товаров.
        // С базой было бы хуже: загрузилась бы вся таблица.
        return catalog
            .OrderBy(item => item.Price)
            .ThenBy(item => item.Name)
            .ThenBy(item => item.Id)
            .Skip((int)offset)
            .Take(pageSize)
            .ToList();
    }

    /// <summary>
    /// Подбирает текст про остаток.
    /// </summary>
    private static string GetStockStatus(int stockQuantity)
    {
        return stockQuantity switch
        {
            0 => "Нет в наличии",
            <= 5 => "Мало осталось",
            _ => "В наличии"
        };
    }

    /// <summary>
    /// Делает отчет по всем категориям, даже по пустым.
    /// </summary>
    private static List<CategoryStockReport>
        BuildCategoryReports(
            IEnumerable<Category> categories,
            IEnumerable<Product> products)
    {
        // GroupJoin дает каждой категории список ее товаров.
        // У пустой категории список просто пустой.
        return categories
            .GroupJoin(
                products,
                category => category.Id,
                product => product.CategoryId,
                (category, categoryProducts) =>
                    new CategoryStockReport(
                        category.Name,
                        categoryProducts.Count(),
                        categoryProducts.Count(
                            product => product.IsActive),
                        categoryProducts.Count(
                            item => item.StockQuantity > 0),
                        categoryProducts.Sum(
                            product => product.StockQuantity),
                        categoryProducts.Sum(item =>
                            item.Price * item.StockQuantity),
                        categoryProducts
                            .Select(item => (decimal?)item.Price)
                            .Average(),
                        categoryProducts
                            .Select(item => (decimal?)item.Price)
                            .Min(),
                        categoryProducts
                            .Select(item => (decimal?)item.Price)
                            .Max()))
            .OrderBy(report => report.CategoryName)
            .ToList();
    }

    /// <summary>
    /// Считает пять самых прибыльных товаров.
    /// </summary>
    private static List<ProductSalesReport>
        BuildTopSellingProducts(
            IEnumerable<Product> products,
            IEnumerable<Order> orders)
    {
        // SelectMany склеивает строки всех заказов в одну ленту.
        // С обычным Select получился бы список списков.
        var orderLines = orders.SelectMany(
            order => order.Items,
            (order, item) => new
            {
                OrderId = order.Id,
                OrderDate = order.CreatedAt,
                item.ProductId,
                item.Quantity,
                item.UnitPrice,
                LineTotal = item.Quantity * item.UnitPrice
            });

        // Join внутренний, поэтому товар без продаж не имеет
        // пары среди строк заказов и в рейтинг не попадет.
        // Distinct нужен, потому что один товар может быть
        // в одном заказе двумя строками, а заказ все равно один.
        return orderLines
            .Join(
                products,
                line => line.ProductId,
                product => product.Id,
                (line, product) => new
                {
                    line.OrderId,
                    line.Quantity,
                    line.LineTotal,
                    ProductId = product.Id,
                    ProductName = product.Name
                })
            .GroupBy(line => new
            {
                line.ProductId,
                line.ProductName
            })
            .Select(group => new ProductSalesReport(
                group.Key.ProductId,
                group.Key.ProductName,
                group.Sum(line => line.Quantity),
                group
                    .Select(line => line.OrderId)
                    .Distinct()
                    .Count(),
                group.Sum(line => line.LineTotal)))
            .OrderByDescending(report => report.Revenue)
            .ThenByDescending(report => report.TotalQuantity)
            .ThenBy(report => report.ProductName)
            .ThenBy(report => report.ProductId)
            .Take(TopProductsCount)
            .ToList();
    }
}
