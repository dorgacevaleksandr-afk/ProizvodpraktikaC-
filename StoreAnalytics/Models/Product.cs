namespace OnlineShop.StoreAnalytics.Models;

/// <summary>
/// Товар из каталога.
/// </summary>
/// <param name="Id">Номер товара.</param>
/// <param name="Name">Название.</param>
/// <param name="CategoryId">Номер категории.</param>
/// <param name="SupplierId">Номер поставщика, если есть.</param>
/// <param name="Price">Цена.</param>
/// <param name="StockQuantity">Остаток на складе.</param>
/// <param name="IsActive">Продается ли товар.</param>
/// <param name="CreatedAt">Дата добавления.</param>
public sealed record Product(
    int Id,
    string Name,
    int CategoryId,
    int? SupplierId,
    decimal Price,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt);
