using OnlineShop.StoreAnalytics.Models;

namespace OnlineShop.StoreAnalytics.Data;

/// <summary>
/// Готовит тестовые данные с фиксированными датами.
/// </summary>
public static class TestDataFactory
{
    /// <summary>
    /// Создает категории. В пятой нет товаров.
    /// </summary>
    /// <returns>Список с данными.</returns>
    public static List<Category> CreateCategories()
    {
        return
        [
            new(1, "Периферия"),
            new(2, "Мониторы"),
            new(3, "Аудио"),
            new(4, "Накопители"),
            new(5, "Игровые кресла"),
        ];
    }

    /// <summary>
    /// Создает поставщиков. У шестого нет товаров.
    /// </summary>
    /// <returns>Список с данными.</returns>
    public static List<Supplier> CreateSuppliers()
    {
        return
        [
            new(1, "ТехноСнаб", 4.8m),
            new(2, "КомпОпт", 4.5m),
            new(3, "ЗвукТорг", 4.2m),
            new(4, "ДискМаркет", 4.6m),
            new(5, "ОфисПлюс", 3.9m),
            new(6, "НовыйПартнер", 5.0m),
        ];
    }

    /// <summary>
    /// Создает товары.
    /// </summary>
    /// <returns>Список с данными.</returns>
    public static List<Product> CreateProducts()
    {
        return
        [
            new(1, "Клавиатура механическая", 1,
                1, 4500m, 12, true,
                new DateTime(2025, 1, 10)),
            new(2, "Клавиатура мембранная", 1,
                2, 1500m, 30, true,
                new DateTime(2025, 2, 10)),
            new(3, "Мышь проводная", 1,
                2, 700m, 25, true,
                new DateTime(2025, 3, 10)),
            new(4, "Мышь беспроводная", 1,
                1, 1500m, 4, true,
                new DateTime(2025, 4, 10)),
            // Товар без поставщика.
            new(5, "Коврик для мыши", 1,
                null, 500m, 40, true,
                new DateTime(2025, 5, 10)),
            // Товар с остатком 0.
            new(6, "Веб-камера", 1,
                5, 3200m, 0, true,
                new DateTime(2025, 6, 10)),
            // Неактивный товар.
            new(7, "Геймпад", 1,
                1, 3900m, 7, false,
                new DateTime(2025, 7, 10)),
            // Цена как у товара 11, категория та же.
            new(8, "Монитор 24 дюйма", 2,
                1, 14000m, 8, true,
                new DateTime(2025, 8, 10)),
            new(9, "Монитор 27 дюймов", 2,
                2, 23000m, 3, true,
                new DateTime(2025, 9, 10)),
            new(10, "Монитор 32 дюйма", 2,
                2, 35000m, 2, true,
                new DateTime(2025, 10, 10)),
            new(11, "Монитор офисный", 2,
                5, 14000m, 10, true,
                new DateTime(2025, 11, 10)),
            new(12, "Наушники накладные", 3,
                3, 5200m, 15, true,
                new DateTime(2025, 12, 10)),
            new(13, "Наушники-вкладыши", 3,
                3, 1200m, 50, true,
                new DateTime(2025, 1, 10)),
            new(14, "Колонки настольные", 3,
                3, 2800m, 6, true,
                new DateTime(2025, 2, 10)),
            new(15, "Микрофон", 3,
                3, 6100m, 5, true,
                new DateTime(2025, 3, 10)),
            new(16, "Старая гарнитура", 3,
                null, 900m, 3, false,
                new DateTime(2025, 4, 10)),
            new(17, "SSD 512 ГБ", 4,
                4, 4300m, 20, true,
                new DateTime(2025, 5, 10)),
            new(18, "SSD 1 ТБ", 4,
                4, 7900m, 11, true,
                new DateTime(2025, 6, 10)),
            new(19, "Жесткий диск 2 ТБ", 4,
                4, 6500m, 0, true,
                new DateTime(2025, 7, 10)),
            new(20, "Флешка 64 ГБ", 4,
                4, 600m, 100, true,
                new DateTime(2025, 8, 10)),
            // Этот товар никто не покупал.
            new(21, "Флешка 128 ГБ", 4,
                4, 990m, 1, true,
                new DateTime(2025, 9, 10)),
            // Категории 99 не существует.
            new(22, "Кабель HDMI", 99,
                5, 450m, 18, true,
                new DateTime(2025, 10, 10)),
        ];
    }

    /// <summary>
    /// Создает заказы.
    /// </summary>
    /// <returns>Список с данными.</returns>
    public static List<Order> CreateOrders()
    {
        return
        [
            new(1, 101, new DateTime(2026, 1, 10),
            [
                new(1, 1, 4500m),
                new(3, 2, 700m),
                new(5, 1, 500m)
            ]),
            new(2, 102, new DateTime(2026, 1, 15),
            [
                new(8, 2, 14000m),
                new(22, 2, 450m)
            ]),
            new(3, 103, new DateTime(2026, 1, 22),
            [
                new(3, 1, 700m),
                new(12, 1, 5200m),
                new(20, 3, 600m)
            ]),
            // Товар 3 тут записан двумя строками.
            new(4, 101, new DateTime(2026, 2, 3),
            [
                new(17, 2, 4300m),
                new(3, 1, 700m),
                new(3, 2, 650m)
            ]),
            new(5, 104, new DateTime(2026, 2, 14),
            [
                new(9, 1, 23000m),
                new(1, 1, 4500m),
                new(13, 2, 1200m)
            ]),
            new(6, 105, new DateTime(2026, 2, 28),
            [
                new(18, 1, 7900m),
                new(20, 5, 600m),
                new(5, 2, 500m)
            ]),
            new(7, 102, new DateTime(2026, 3, 5),
            [
                new(10, 1, 35000m),
                new(14, 1, 2800m),
                new(3, 1, 700m)
            ]),
            new(8, 106, new DateTime(2026, 3, 19),
            [
                new(12, 2, 5000m),
                new(15, 1, 6100m),
                new(2, 1, 1500m)
            ]),
            new(9, 103, new DateTime(2026, 4, 2),
            [
                new(8, 1, 13500m),
                new(4, 2, 1500m),
                new(6, 1, 3200m),
                new(19, 1, 6500m)
            ]),
        ];
    }
}
