namespace OnlineShop.StoreAnalytics.Models;

/// <summary>
/// Товар в том виде, в каком его показывает каталог.
/// </summary>
/// <param name="Id">Номер товара.</param>
/// <param name="Name">Название.</param>
/// <param name="CategoryName">Название категории.</param>
/// <param name="SupplierName">Название поставщика.</param>
/// <param name="Price">Цена без налога.</param>
/// <param name="PriceWithTax">Цена с НДС.</param>
/// <param name="StockStatus">Что с остатком.</param>
/// <param name="IsActive">Продается ли товар.</param>
public sealed record ProductCatalogItem(
    int Id,
    string Name,
    string CategoryName,
    string SupplierName,
    decimal Price,
    decimal PriceWithTax,
    string StockStatus,
    bool IsActive);

/// <summary>
/// Итоговый отчет по магазину.
/// </summary>
/// <param name="TotalProducts">Всего товаров.</param>
/// <param name="ActiveProducts">Активных товаров.</param>
/// <param name="OutOfStockProducts">Закончившихся.</param>
/// <param name="TotalStockValue">Стоимость склада.</param>
/// <param name="AverageActiveProductPrice">Средняя цена.</param>
/// <param name="CatalogPage">Страница каталога.</param>
/// <param name="Categories">Отчет по категориям.</param>
/// <param name="TopSellingProducts">Топ продаж.</param>
public sealed record StoreAnalyticsReport(
    int TotalProducts,
    int ActiveProducts,
    int OutOfStockProducts,
    decimal TotalStockValue,
    decimal? AverageActiveProductPrice,
    IReadOnlyList<ProductCatalogItem> CatalogPage,
    IReadOnlyList<CategoryStockReport> Categories,
    IReadOnlyList<ProductSalesReport> TopSellingProducts);

/// <summary>
/// Остатки по одной категории.
/// </summary>
/// <param name="CategoryName">Название категории.</param>
/// <param name="ProductCount">Всего товаров.</param>
/// <param name="ActiveProductCount">Активных.</param>
/// <param name="InStockProductCount">В наличии.</param>
/// <param name="TotalStockQuantity">Общий остаток.</param>
/// <param name="TotalStockValue">Стоимость запасов.</param>
/// <param name="AveragePrice">Средняя цена.</param>
/// <param name="MinPrice">Минимальная цена.</param>
/// <param name="MaxPrice">Максимальная цена.</param>
public sealed record CategoryStockReport(
    string CategoryName,
    int ProductCount,
    int ActiveProductCount,
    int InStockProductCount,
    int TotalStockQuantity,
    decimal TotalStockValue,
    decimal? AveragePrice,
    decimal? MinPrice,
    decimal? MaxPrice);

/// <summary>
/// Продажи одного товара.
/// </summary>
/// <param name="ProductId">Номер товара.</param>
/// <param name="ProductName">Название товара.</param>
/// <param name="TotalQuantity">Сколько штук продали.</param>
/// <param name="OrdersCount">В скольких заказах был.</param>
/// <param name="Revenue">Выручка.</param>
public sealed record ProductSalesReport(
    int ProductId,
    string ProductName,
    int TotalQuantity,
    int OrdersCount,
    decimal Revenue);

/// <summary>
/// Группа товаров по категории и диапазону цен.
/// </summary>
/// <param name="CategoryName">Название категории.</param>
/// <param name="LowerBound">Нижняя граница цены.</param>
/// <param name="ProductNames">Товары в группе.</param>
public sealed record PriceRangeReport(
    string CategoryName,
    decimal LowerBound,
    IReadOnlyList<string> ProductNames);
