namespace OnlineShop.StoreAnalytics.Models;

/// <summary>
/// Категория товаров.
/// </summary>
/// <param name="Id">Номер категории.</param>
/// <param name="Name">Название категории.</param>
public sealed record Category(
    int Id,
    string Name);
